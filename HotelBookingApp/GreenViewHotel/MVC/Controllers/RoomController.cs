using DataAccess.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC.Models;

namespace MVC.Controllers
{
    [Authorize]
    public class RoomController : Controller
    {
        private readonly IHotelRepo _repo;
        public RoomController(IHotelRepo repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public IActionResult Index()
        {
            List<DataAccess.Model.Room> room = _repo.GetAllRooms();
            if (room == null)
                return View("Error");
            List<MVC.Models.Room> list = new List<MVC.Models.Room>();
            foreach (var item in room)
            {
                MVC.Models.Room temp = new Models.Room();
                temp.RoomNumber = item.RoomNumber;
                temp.RoomId = item.RoomId;
                temp.PricePerNight = item.PricePerNight;
                temp.RoomType = item.RoomType;
                list.Add(temp);
            }
            return View(list);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Room room)
        {
            if (!ModelState.IsValid)
                return View(room);

            if (room == null)
                return View("Error");

            DataAccess.Model.Room temp = new DataAccess.Model.Room();
            temp.RoomNumber = room.RoomNumber;
            temp.RoomId = room.RoomId;
            temp.PricePerNight = room.PricePerNight;
            temp.RoomType = room.RoomType;
            _repo.AddRoom(temp);
            return RedirectToAction("Index", "Room");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            DataAccess.Model.Room room = _repo.GetRoomById(id);
            if(room == null)
                return View("Error");

            MVC.Models.Room temp = new MVC.Models.Room();
            temp.RoomNumber = room.RoomNumber;
            temp.RoomId= room.RoomId;
            temp.PricePerNight= room.PricePerNight;
            temp.RoomType= room.RoomType;

            return View(temp);
        }

        
    }
}
