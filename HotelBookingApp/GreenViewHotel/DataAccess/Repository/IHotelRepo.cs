using DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public interface IHotelRepo
    {
        public bool AddRoom(Room room);
        public Room GetRoomById(int id);
        public List<Room> GetAllRooms();
        public bool AddReservation(Reservation reservation);
        public List<Reservation> GetAllReservations();

        public User ValidateUser(String username, string password);
    }
}
