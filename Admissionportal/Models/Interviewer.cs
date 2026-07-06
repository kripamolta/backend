using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace Admissionportal.Models
{
    public class Interviewer
    {

        [Key]
        public int InterviewerId { get; set; }


        public int LoginId { get; set; }

        [ForeignKey("LoginId")]

        [JsonIgnore]
        public Login? Login { get; set; }

        public string Name { get; set; }
        public string ContactNumber { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }

        public bool Status { get; set; }

     

    }
}
