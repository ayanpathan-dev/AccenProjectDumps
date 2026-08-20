using DataAccess.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MVC.Controllers
{
    [Authorize]
    public class ReservationController : Controller
    {
        private readonly IHotelRepo _repo;
        public ReservationController(IHotelRepo repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public IActionResult Index()
        {
            List<DataAccess.Model.Reservation> Reservations =_repo.GetAllReservations();
            if(Reservations == null)
                return NotFound();

            List<MVC.Models.Reservation> list = new List<MVC.Models.Reservation>();
            foreach (var item in Reservations)
            {
                MVC.Models.Reservation temp = new MVC.Models.Reservation();
                temp.ReservationId = item.ReservationId;
                temp.RoomId = item.RoomId;
                temp.CheckInDate = item.CheckInDate;
                temp.Room = new MVC.Models.Room
                {
                    RoomId = item.Room.RoomId,
                    RoomNumber = item.Room.RoomNumber,
                    PricePerNight = item.Room.PricePerNight,
                    RoomType = item.Room.RoomType,

                };
                list.Add(temp);
            }
            return View(list);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.RoomId = new SelectList(_repo.GetAllRooms(),"RoomId", "RoomNumber");
            return View();
        }
        [HttpPost]
        public IActionResult Create(MVC.Models.Reservation reservation)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.RoomId = new SelectList(_repo.GetAllRooms(), "RoomId", "RoomNumber");
                return View(reservation);
            }
                

            DataAccess.Model.Reservation temp = new DataAccess.Model.Reservation();
            temp.ReservationId = reservation.ReservationId;
            temp.CheckInDate = reservation.CheckInDate;
            temp.RoomId = reservation.RoomId;

            _repo.AddReservation(temp);
            return RedirectToAction("Index");
        }
    }
}
