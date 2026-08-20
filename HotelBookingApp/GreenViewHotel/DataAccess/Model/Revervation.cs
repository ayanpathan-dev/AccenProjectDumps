using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Model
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
