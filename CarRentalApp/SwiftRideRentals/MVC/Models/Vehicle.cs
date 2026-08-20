
using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }

        [Required(ErrorMessage = "Model Name Required")]
        [StringLength(40,MinimumLength =3)]
        public string Model { get; set; }

        [Required(ErrorMessage ="Registration Number Required")]
        [RegularExpression(@"^[A-Z]{2}\d{1,2}[A-Z]{1,3}\d{4}$")]
        public string RegistrationNo { get; set; }

        [Required]
        public decimal DailyRate { get; set; }

        public List<Booking>? Bookings { get; set; }

    }
}
