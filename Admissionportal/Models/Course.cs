using System.ComponentModel.DataAnnotations;

namespace Admissionportal.Models
{
    public class Course
    {

        [Key]
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public string Department { get; set; }

        public string CourseType { get; set; }

        public string Duration { get; set; }

        public int TotalSeats { get; set; }
        public decimal Fees { get; set; }

        public string Eligibility { get; set; }

        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }

        public bool Status { get; set; }
    }
}
