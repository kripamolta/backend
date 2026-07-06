using Admissionportal.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Admissionportal.Models;
using Microsoft.EntityFrameworkCore;

namespace Admissionportal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationController : ControllerBase
    {
        private readonly ContextClass _context;

        public ApplicationController(ContextClass context)
        {
            _context = context;
        }
        //[HttpGet("all")]
        //public IActionResult GetAll()
        //{
        //    return Ok(_context.Applications.ToList());
        //}



        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var data = _context.Applications
                .Include(x => x.Candidate)
                .ToList();

            return Ok(data);
        }
        [HttpPost]
        public IActionResult Add(Application application)
        {
            _context.Applications.Add(application);
            _context.SaveChanges();

            return Ok(application);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Application application)
        {
            var data = _context.Applications.Find(id);

            if (data == null)
            {
                return NotFound();
            }

            data.Phone = application.Phone;
            data.Address = application.Address;
            data.Qualification = application.Qualification;
            data.Institution = application.Institution;
            data.Board = application.Board;
            data.PassingYear = application.PassingYear;
            data.Percentage = application.Percentage;
            data.Course = application.Course;
            data.Skills = application.Skills;
            data.Status = application.Status;
            data.Marks = application.Marks;
            data.Remarks = application.Remarks;

            _context.SaveChanges();

            return Ok(data);
        }
        // STATUS UPDATE
        [HttpPut("status/{id}")]
        public IActionResult UpdateStatus(int id, StatusDto dto)
        {
            var data = _context.Applications.Find(id);

            if (data == null)
            {
                return NotFound();
            }

            data.Status = dto.Status;

            _context.SaveChanges();

            return Ok(data);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var data = _context.Applications.Find(id);

            if (data == null)
            {
                return NotFound();
            }

            _context.Applications.Remove(data);

            _context.SaveChanges();

            return Ok();
        }
    
}
}
