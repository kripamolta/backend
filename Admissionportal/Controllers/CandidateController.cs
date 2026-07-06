using Admissionportal.Data;
using Admissionportal.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Admissionportal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidateController : ControllerBase
    {


        private readonly ContextClass _context;

        public CandidateController(ContextClass context)
        {
            _context = context;
        }


        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var data = _context.Candidates.Find(id);

            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }


        //[HttpPost]
        //public IActionResult addStudent(Candidate candidate)
        //{
        //    candidate.CreatedDate = DateTime.Now;

        //    _context.Candidates.Add(candidate);

        //    _context.SaveChanges();

        //    return Ok(candidate);
        //}

    } 
}
