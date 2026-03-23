using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using SignUpLoginPractice1.Models;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System.Data;

namespace SignUpLoginPractice1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PincodeController : ControllerBase
    {
        DBLayer db;
        public PincodeController(IConfiguration config)
        {
            db = new DBLayer(config);
        }

        [HttpGet("{pincode}")]
        public IActionResult Pincode(string pincode)
        {
           DataTable dt = db.table("sp_SignUp", new SqlParameter[]
            {
                new SqlParameter("@action" , "pincode"),
                new SqlParameter("@pincode" , pincode)
            });

            return Content(JsonConvert.SerializeObject(dt), "application/json");
        }

    }
}
