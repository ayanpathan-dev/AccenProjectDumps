using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }

        [Required]
        [StringLength(40)]
        public string Model { get; set; }

        [Required]
        [StringLength(15)]
        public string RegistrationNo { get; set; }

        [Required]
        public decimal DailyRate { get; set; }

        public List<Booking> Bookings { get; set; }
        
    }
}
