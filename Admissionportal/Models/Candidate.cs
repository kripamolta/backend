using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Admissionportal.Models
{
    public class Candidate
    {

        [Key]
        public int CandidateId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public string Gender { get; set; }

        public DateTime DOB { get; set; }

    

   
        

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int LoginId { get; set; }

        [ForeignKey("LoginId")]

        [JsonIgnore]
    
        public Login? Login { get; set; }
       
    }

}


