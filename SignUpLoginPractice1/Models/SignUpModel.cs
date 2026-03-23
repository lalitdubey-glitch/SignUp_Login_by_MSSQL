using Microsoft.Extensions.FileProviders;
using System.ComponentModel.DataAnnotations;

namespace SignUpLoginPractice1.Models
{
    public class SignUpModel
    {
        [Required(ErrorMessage ="Please Enter Name")]
        public string name {  get; set; }
        public string email {  get; set; }
        public string pass {  get; set; }
        public string gender {  get; set; }
        public List<string> hobby {  get; set; }
        public string profession {  get; set; }
        public DateOnly dob {  get; set; }
        public IFormFile img {  get; set; }
        public string pincode {  get; set; }
        public string state {  get; set; }
        public string dist {  get; set; }
        public string vill {  get; set; } 
    }
}
