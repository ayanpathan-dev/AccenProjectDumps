using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Model
{
    public class Room
    {
        [Key]
        public int RoomId { get; set; }

        [Required]
        [StringLength(10)]
        public string RoomNumber { get; set; }

        [Required]
        [StringLength(20)]
        public string RoomType { get; set; }

        [Required]
        public decimal PricePerNight { get; set; }

        public List<Reservation>? Reservations { get; set; }
    }
}
