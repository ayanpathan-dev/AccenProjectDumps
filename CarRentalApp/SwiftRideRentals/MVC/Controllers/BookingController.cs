using DataAccess.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC.Models;

namespace MVC.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly IRentalRepo repo;

        public BookingController(IRentalRepo repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            List<DataAccess.Models.Booking> list = repo.GetAllBookings();
            List<MVC.Models.Booking> Bookings = new List<Models.Booking>();
            foreach (var booking in list)
            {
                MVC.Models.Booking temp = new MVC.Models.Booking();
                temp.BookingId = booking.BookingId;
                temp.BookingDate = booking.BookingDate;
                temp.VehicleId = booking.VehicleId;
                temp.Vehicle = new MVC.Models.Vehicle
                {
                    VehicleId = booking.Vehicle.VehicleId,
                    Model = booking.Vehicle.Model,
                    RegistrationNo = booking.Vehicle.RegistrationNo,
                    DailyRate = booking.Vehicle.DailyRate
                };
                Bookings.Add(temp);
           
            }
            return View(Bookings);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.VehicleId = new SelectList(repo.GetAllVehicles(),"VehicleId","Model");
            return View();
        }
        [HttpPost]
        public IActionResult Create(Booking booking)
        {

            foreach (var error in ModelState)
            {
                Console.WriteLine(
                    $"FIELD: {error.Key} | " +
                    $"ERROR: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}"
                );
            }

            if (!ModelState.IsValid)
            {
                Console.WriteLine("Error");
                ViewBag.VehicleId = new SelectList(repo.GetAllVehicles(),"VehicleId","Model");
                return View(booking);
            }
            var dalBooking = new DataAccess.Models.Booking
            {
                VehicleId = booking.VehicleId,
                BookingDate = booking.BookingDate,
            };

            repo.AddBooking(dalBooking);
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var booking = repo.GetAllBookings().FirstOrDefault(b=>b.BookingId == id);
            if (booking == null)
                return NotFound();
            var list = new MVC.Models.Booking();
             
            
                Booking temp = new Booking();
                temp.BookingDate = booking.BookingDate;
                temp.BookingId = booking.BookingId;
                temp.VehicleId = booking.VehicleId;
                temp.Vehicle = new MVC.Models.Vehicle
                {
                    VehicleId = booking.Vehicle.VehicleId,
                    Model=booking.Vehicle.Model,
                    DailyRate=booking.Vehicle.DailyRate,
                    RegistrationNo=booking.Vehicle.RegistrationNo,
                };
            
            

            if (booking == null)
                return NotFound();

            return View(temp);
        }
        
    }
}
