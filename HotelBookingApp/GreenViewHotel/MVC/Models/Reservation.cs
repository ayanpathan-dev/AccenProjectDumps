using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class Reservation
    {
        [Key]
        public int ReservationId { get; set; }

        [Required]
        public int RoomId { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime CheckInDate { get; set; }

        public Room? Room { get; set; }
    }
}
