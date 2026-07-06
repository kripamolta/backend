using Admissionportal.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Admissionportal.Models;

namespace Admissionportal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {


        private readonly ContextClass _context;

        public LoginController(ContextClass context)
        {
            _context = context;
        }



        [HttpPost]
        public IActionResult CheckLogin([FromBody] LoginDto dto)
        {
            var user = _context.Login.FirstOrDefault(x =>
                x.EmailId == dto.EmailId &&
                x.Password == dto.Password);

            if (user == null)
            {
                return Unauthorized();
            }

            var candidate = _context.Candidates
                .FirstOrDefault(x => x.LoginId == user.LoginId);

            return Ok(new
            {
                loginId = user.LoginId,
                candidateId = candidate?.CandidateId,
                emailId = user.EmailId,
                role = user.Role
            });
        }
    }
}
