using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Abstractions;
using Newtonsoft.Json;
using SignUpLoginPractice1.Models;
using System.Data;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;

namespace SignUpLoginPractice1.Controllers
{
    public class HomeController : Controller
    { 
        DBLayer db;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;
        public HomeController(IConfiguration config, IWebHostEnvironment env)
        {
            _env = env;
            db = new DBLayer(config); 
            _config = config;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult GetAll()
        {
           DataTable dt = db.table("sp_SignUp", new SqlParameter[]
            {
                new SqlParameter("@action","SelectAll")
            });
            if (dt.Rows.Count > 0)
            {
                return Content(JsonConvert.SerializeObject(dt), "application/json");
            }
            else
            {
                return Json(new { success = false });
            }
        }
        public IActionResult GetOne(int? id)
        {
           DataTable dt = db.table("sp_SignUp", new SqlParameter[]
            {
                new SqlParameter("@action","SelectOne"),
                new SqlParameter("@id",id),
                
            });
            if (dt.Rows.Count > 0)
            {
                return Content(JsonConvert.SerializeObject(dt), "application/json");
            }
            else
            {
                return Json(new { success = false });
            }
        }

        [HttpPost]
        public IActionResult Delete(int? id)
        {
            SqlParameter msg = new SqlParameter("@msg", SqlDbType.VarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
           DataTable dt = db.table("sp_SignUp", new SqlParameter[]
            {
                new SqlParameter("@action","delete"),
                new SqlParameter("@id", id),
                msg
            });
            string resMsg = msg.Value.ToString();
            if (resMsg=="Success")
            {
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false });
            }
        }
        public IActionResult SignUp()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SignUp(SignUpModel s, int? id)
        {
            string HashPass =null;
            if (s.pass != null)
            {
                HashPass = BCrypt.Net.BCrypt.HashPassword(s.pass);
            }
            string action = "";
            string pic = null;
            if ((s.img != null))
            {
                string filename = Path.GetFileName(s.img.FileName);
                string path = Path.Combine(_env.WebRootPath,"UImg", filename);
                using var stream = new FileStream(path, FileMode.Create);
                s.img.CopyTo(stream);
                pic = filename;
            }
            SqlParameter msg = new SqlParameter("@msg", SqlDbType.VarChar, 255)
            {
                Direction = ParameterDirection.Output
            };
            
            if (id.HasValue)
            {
                action = "edit";
            }
            else
            {
                action = "add";
            }

                int res = db.ExecuteQuery("sp_SignUp", new SqlParameter[]
                {
                new SqlParameter("@action" , action),
                new SqlParameter("@id" , id!=null?id:DBNull.Value),
                new SqlParameter("@name" , s.name),
                new SqlParameter("@email" , s.email),
                new SqlParameter("@pass" , HashPass!=null?HashPass:DBNull.Value),
                new SqlParameter("@gender" , s.gender),
                new SqlParameter("@hobby" , s.hobby!=null?string.Join(",",s.hobby):DBNull.Value),
                new SqlParameter("@profession" , s.profession),
                new SqlParameter("@dob" , s.dob),
                new SqlParameter("@img" , pic!=null?pic:DBNull.Value),
                new SqlParameter("@pincode" , s.pincode),
                new SqlParameter("@state" , s.state),
                new SqlParameter("@dist" , s.dist),
                new SqlParameter("@vill" , s.vill),
                msg
                });

            string msgRes = msg.Value.ToString();

            if (msgRes == "Success")
            {
                return Json(new { success = true });
            }
            else if(msgRes== "Email Already Exists")
            {
                return Json(new { success = false });
            }

                return View();
        }
        public IActionResult Login()
        {
            ViewBag.email = Request.Cookies["email"];
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginModel l)
        {
           DataTable dt = db.table("sp_SignUp", new SqlParameter[]
           {
                new SqlParameter("@action","SelectOne"),
                new SqlParameter("@email",l.email),

           });
            if (dt.Rows.Count > 0)
            {
                bool isMatched = BCrypt.Net.BCrypt.Verify(l.pass , dt.Rows[0]["pass"].ToString() );
                if (isMatched)
                {
                    Response.Cookies.Append("email", dt.Rows[0]["email"].ToString(), new CookieOptions
                    {
                        Expires = DateTime.Now.AddDays(7),
                        HttpOnly = true, //JavaScript se access nahi hogi.
                        Secure = true //Sirf HTTPS par chalegi.
                    });

                    return Content(JsonConvert.SerializeObject(dt), "application/json");
                }
                else
                {
                    return Json(new { success = false });
                }
                
            }
            else
            {
                return Json(new { success = false });
            }  
        }

        public IActionResult ForgotPass()
        {
            return View();
        }

        [HttpGet]
        public IActionResult VerifyOTP()
        {
            return View();
        }

        [HttpPost]
        public IActionResult VerifyOTP(int? EnterOTP)
        {
            int? otp = HttpContext.Session.GetInt32("otp");
            string email = HttpContext.Session.GetString("email");

            if (otp == EnterOTP)
            { 
                HttpContext.Session.Remove("otp");
                return Json(new {success =  true});
            }
            else
            {
                return Json(new { success = false });
            } 
        }
        public IActionResult ChangePass()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ChangePass(string? pass)
        {
            SqlParameter msg = new SqlParameter("@msg", SqlDbType.VarChar, 255)
            {
                Direction = ParameterDirection.Output
            };

            string hashPass = BCrypt.Net.BCrypt.HashPassword(pass);

            string email = HttpContext.Session.GetString("email");

           int res= db.ExecuteQuery("sp_SignUp", new SqlParameter[]
            {
                new SqlParameter("@action","updatePass"),
                new SqlParameter("@pass",hashPass),
                new SqlParameter("@email",email),
                msg
            });

            string ResMsg = msg.Value.ToString();
            if (ResMsg == "Success")
            {
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false });
            } 
        }

        [HttpPost]
        public IActionResult SendOtp(string email)
        {
            Random r = new Random();
            int otp = r.Next(111111, 999999);
             
            HttpContext.Session.SetInt32("otp", otp);
            HttpContext.Session.SetString("email", email);

            string AdminEmail = _config["EmailSettings:Email"];
            string AdminPass = _config["EmailSettings:Password"];

            SmtpClient smtp = new SmtpClient()
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                Credentials = new NetworkCredential(AdminEmail, AdminPass)
            };

            MailMessage msg = new MailMessage(
                new MailAddress(AdminEmail, "Lalit Dubey"), // sender email
                new MailAddress(email) // reciever email
            );

            msg.Body = $"<h2>Thanks for connecting us! <p>Your OTP is: {otp}</p></h2>";
            msg.Subject = "Send OTP";
            msg.IsBodyHtml = true;

            smtp.Send(msg);

            return Json(new { success = true });
        }
        public IActionResult Logout()
        {
            Response.Cookies.Delete("email");
            return RedirectToAction("Login");
        }
        public IActionResult Dashboard()
        {
            if (Request.Cookies["email"] != null)
            {
                ViewBag.email = Request.Cookies["email"];
                return View();
            }
            else
            {
               return RedirectToAction("Login");
            }
            
        }
    }
}
