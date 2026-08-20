using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class User
    {
        [Key]
        public String Username { get; set; }
        [Required]
        [StringLength(14, MinimumLength = 4,ErrorMessage ="Password ahould be greater then 3 and less then 14")]
        [DataType(DataType.Password)]
        public String Password { get; set; }
    }
}
