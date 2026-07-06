using System.ComponentModel.DataAnnotations;

namespace Admissionportal.Models
{
    public class Login
    {
        [Key]
        public int LoginId { get; set; }

        public string EmailId { get; set; }

        public string Password { get; set; }

        public string Role { get; set; }
    }
}
