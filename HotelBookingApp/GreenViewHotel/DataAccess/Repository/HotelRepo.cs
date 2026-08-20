using DataAccess.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class HotelRepo : IHotelRepo
    {
        private readonly HotelDbContext _context;

        public HotelRepo(HotelDbContext context)
        {
            _context = context;
        }

        public bool AddReservation(Reservation reservation)
        {
            if (reservation == null)
            {
                return false;
            }

            try
            {
                _context.Reservations.Add(reservation);
                return _context.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }


        }

        public bool AddRoom(Room room)
        {
            if (room == null)
            {
                return false;
            }
            try
            {
                _context.Rooms.Add(room);
                return _context.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public List<Reservation> GetAllReservations()
        {
            try
            {
                return _context.Reservations.Include(x => x.Room).ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<Room> GetAllRooms()
        {
            try
            {
                return _context.Rooms.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Room GetRoomById(int id)
        {
            try
            {
                Room room = _context.Rooms.FirstOrDefault(x => x.RoomId == id);
                return room;

            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public User ValidateUser(String username, string password)
        {
            User user = null;
            try
            {
                user = _context.Users.FirstOrDefault(x => x.Username == username && x.Password == password);

            }
            catch (Exception ex)
            {
                user = null;
            }
            return user;

        }
    }
}
