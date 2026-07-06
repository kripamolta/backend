using Admissionportal.Data;
using Admissionportal.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Admissionportal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterviewsController : ControllerBase
    {

        private readonly ContextClass _context;

        public InterviewsController(ContextClass context)
        {
            _context = context;
        }


        [HttpGet("all")]
        public IActionResult GetInterviewers()
        {
            return Ok(_context.Interviewers.ToList());
        }

        // POST

      
        [HttpPost]
        public IActionResult AddInterviewer(Interviewer interviewer)
        {
            interviewer.CreatedDate = DateTime.Now;

            interviewer.Status = true;

            interviewer.LoginId = 1;

            _context.Interviewers.Add(interviewer);

            _context.SaveChanges();

            return Ok(interviewer);
        }

        // UPDATE

        [HttpPut("{id}")]
        public IActionResult UpdateInterviewer(int id, Interviewer interviewer)
        {
            var existing = _context.Interviewers.Find(id);

            if (existing == null)
                return NotFound();

            existing.LoginId = interviewer.LoginId;
            existing.Name = interviewer.Name;
            existing.ContactNumber = interviewer.ContactNumber;
            existing.Remarks = interviewer.Remarks;
            existing.CreatedDate = interviewer.CreatedDate;
            existing.Status = interviewer.Status;

            _context.SaveChanges();

            return Ok(existing);
        }

        // DELETE

        [HttpDelete("{id}")]
        public IActionResult DeleteInterviewer(int id)
        {
            var interviewer = _context.Interviewers.Find(id);

            if (interviewer == null)
                return NotFound();

            _context.Interviewers.Remove(interviewer);

            _context.SaveChanges();

            return Ok();
        }



    }
}
