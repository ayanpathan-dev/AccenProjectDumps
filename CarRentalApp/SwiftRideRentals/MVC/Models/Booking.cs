using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        public int VehicleId { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime BookingDate { get; set; }

        
        public Vehicle? Vehicle { get; set; }

    }
}
