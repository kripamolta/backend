namespace Admissionportal.Models
{
    public class SignupDto
    {
        // Candidate fields

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string Gender { get; set; }

        public DateTime DOB { get; set; }

        // Login fields

        public string EmailId { get; set; }

        public string Password { get; set; }

        public string Role { get; set; }
    }
}
