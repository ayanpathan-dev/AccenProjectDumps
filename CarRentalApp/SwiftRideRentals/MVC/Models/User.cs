using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class User
    {
        [Key]
        [Required(ErrorMessage ="Email Required")]
        public string EmailId { get; set; }=string.Empty;

        [Required]
        public string Password { get; set; }=string.Empty;

    }
}
