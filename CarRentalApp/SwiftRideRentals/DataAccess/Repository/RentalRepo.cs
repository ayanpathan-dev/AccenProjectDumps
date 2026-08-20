using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class RentalRepo : IRentalRepo
    {
        private readonly RentalDbcontext dbcontext;
        public RentalRepo(RentalDbcontext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public bool AddBooking(Booking booking)
        {
           dbcontext.Bookings.Add(booking);
            return dbcontext.SaveChanges() >0;
        }

        public bool AddVehicle(Vehicle vehicle)
        {
           dbcontext.Vehicles.Add(vehicle);
            return dbcontext.SaveChanges() >0;
        }

        public bool DeleteVehicle(int id)
        {
           Vehicle vehicle = dbcontext.Vehicles.FirstOrDefault(x=>x.VehicleId == id);
            dbcontext.Vehicles.Remove(vehicle);
            return dbcontext.SaveChanges() >0;
        }

        public List<Booking> GetAllBookings()
        {
            return dbcontext.Bookings
                .Include(b => b.Vehicle)
                .ToList();
        }
        public List<Vehicle> GetAllVehicles()
        {
           return dbcontext.Vehicles.ToList();
        }

        public Vehicle GetVehicleById(int Id)
        {
            return dbcontext.Vehicles.FirstOrDefault(x => x.VehicleId == Id);
        }

        public bool Update(Vehicle vehicle)
        {
           if(vehicle == null)
            {
                return false;
            }
           Vehicle temp = dbcontext.Vehicles.FirstOrDefault(x=> x.VehicleId==vehicle.VehicleId);
            if (temp == null)
                return false;

            
            temp.DailyRate = vehicle.DailyRate;
            temp.Model = vehicle.Model;
            temp.RegistrationNo = vehicle.RegistrationNo;
            
          
            return dbcontext.SaveChanges() > 0;
        }
    }
}
