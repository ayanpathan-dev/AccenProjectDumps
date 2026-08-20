using DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public interface IRentalRepo
    {
        public bool AddVehicle(Vehicle vehicle);
        public Vehicle GetVehicleById(int Id);
        public List<Vehicle> GetAllVehicles();
        public bool AddBooking (Booking booking);
        public List <Booking> GetAllBookings();

        public bool DeleteVehicle (int id);

        public bool Update(Vehicle vehicle);
    }
}
