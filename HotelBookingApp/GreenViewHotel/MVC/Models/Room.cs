using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    
    public class Room
    {
        [Key]
        public int RoomId { get; set; }

        [Required]
        [StringLength(10,ErrorMessage ="Room Number should of 10 length")]
        public string RoomNumber { get; set; }

        [Required]
        [StringLength(20,ErrorMessage ="Rooom type should be of 20 length")]
        public string RoomType { get; set; }

        [Required]
        public decimal PricePerNight { get; set; }

        public List<Reservation>? Reservations { get; set; }
    }
}
