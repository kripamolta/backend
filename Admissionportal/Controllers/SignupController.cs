using Admissionportal.Data;
using Admissionportal.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Admissionportal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SignupController : ControllerBase
    {
        private readonly ContextClass _context;

        public SignupController(ContextClass context)
        {
            _context = context;
        }


        [HttpPost]
        public IActionResult Register(SignupDto dto)
        {
            var login = new Login
            {
                EmailId = dto.EmailId,
                Password = dto.Password,
                Role = dto.Role
            };

            _context.Login.Add(login);

            _context.SaveChanges();

            var candidate = new Candidate
            {
                FirstName = dto.FirstName,
                MiddleName = dto.MiddleName,
                LastName = dto.LastName,
                Gender = dto.Gender,
                DOB = dto.DOB,
                CreatedDate = DateTime.Now,
                LoginId = login.LoginId
            };

            _context.Candidates.Add(candidate);
            _context.SaveChanges();

            return Ok();
        }
    }

}