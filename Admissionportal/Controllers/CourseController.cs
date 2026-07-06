using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Admissionportal.Data;
using Admissionportal.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
namespace Admissionportal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {

        private readonly ContextClass _context;

        public CourseController(ContextClass context)
        {
            _context = context;
        }


        [HttpGet("all")]
        public IActionResult GetCourses()
        {
            return Ok(_context.Courses.ToList());
        }



        [HttpGet("search")]
        public IActionResult GetCourse([FromQuery] string courseName)
        {
            var courses = _context.Courses
                          .Where(c => c.CourseName == courseName)
                          .ToList();

            return Ok(courses);
        }

        // POST
        [HttpPost]
        public IActionResult AddCourse(Course course)
        {
            _context.Courses.Add(course);
            _context.SaveChanges();

            return Ok(course);
        }



        // UPDATE COURSE
        [HttpPut("{id}")]
        public IActionResult UpdateCourse(int id, Course course)
        {
            var existing = _context.Courses.Find(id);

            if (existing == null)
                return NotFound();

            existing.CourseName = course.CourseName;
            existing.CourseCode = course.CourseCode;
            existing.Department = course.Department;
            existing.CourseType = course.CourseType;
            existing.Duration = course.Duration;
            existing.TotalSeats = course.TotalSeats;
            existing.Fees = course.Fees;
            existing.Eligibility = course.Eligibility;
            existing.Description = course.Description;
            existing.CreatedDate = course.CreatedDate;
            existing.Status = course.Status;

            _context.SaveChanges();

            return Ok(existing);
        }

        // DELETE COURSE
        [HttpDelete("{id}")]
        public IActionResult DeleteCourse(int id)
        {
            var course = _context.Courses.Find(id);

            if (course == null)
                return NotFound();

            _context.Courses.Remove(course);
            _context.SaveChanges();

            return Ok();
        }


    }
}
