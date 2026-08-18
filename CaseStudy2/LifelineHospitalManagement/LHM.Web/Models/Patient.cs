using System.ComponentModel.DataAnnotations;

namespace LHM.Web.Models
{
    public class Patient
    {
        [Key]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Patient Name is required")]
        [StringLength(20, MinimumLength = 4)]
        public string PatientName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]{10}$",
            ErrorMessage = "Enter valid Contact Number")]
        public string ContactNo { get; set; } = string.Empty;

        // Calculated property (not stored in DB)
        public int Age
        {
            get
            {
                int age = DateTime.Today.Year - DateOfBirth.Year;

                if (DateOfBirth.Date > DateTime.Today.AddYears(-age))
                    age--;

                return age;
            }
        }


    }
}
