using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace Admissionportal.Models
{
    public class Application
    {
        [Key]
        public int ApplicationId { get; set; }

        
        public int CandidateId { get; set; }

        [ForeignKey("CandidateId")]
   
        public Candidate? Candidate { get; set; }

     

      

        public string Phone { get; set; }

        public string Address { get; set; }
        // Academic Details

        public string Qualification { get; set; }

        public string Institution { get; set; }

        public string Board { get; set; }

        public int PassingYear { get; set; }

        public string Percentage { get; set; }

        public string Course { get; set; }

        public string Skills { get; set; }



        public string Status { get; set; } = "Applied";
        // Interview Marks
        public int? Marks { get; set; }

        // Interviewer Comments
        public string? Remarks { get; set; }
    }
}
