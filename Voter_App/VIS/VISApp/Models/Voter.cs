using System.ComponentModel.DataAnnotations;

namespace VISApp.Models
{
    public class Voter
    {
        [Required]
        public int VoterId { get; set; }
        [Required]
        [StringLength(75,ErrorMessage ="Name should be less then 76")]
        public string VoterName { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        [DataType(DataType.Date)]
        [Display(Name ="Date Of Birth (mm/dd/yyyy)")]
        public DateTime Dob { get; set; }
        [Required]
        [StringLength(6,ErrorMessage ="Gender lenght should be less then 7")]
        public string Gender { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string EmailId { get; set; }
        [Required]
        public long PhoneNumber { get; set; }
    }
}
