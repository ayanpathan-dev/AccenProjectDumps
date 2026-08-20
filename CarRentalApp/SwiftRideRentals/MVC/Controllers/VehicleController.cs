using DataAccess.Models;
using DataAccess.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC.Models;

namespace MVC.Controllers
{
    [Authorize]
    public class VehicleController : Controller
    {
        private readonly IRentalRepo _repo;
        public VehicleController (IRentalRepo repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        { 
            List<DataAccess.Models.Vehicle> Vehiclelist = _repo.GetAllVehicles();
            List<MVC.Models.Vehicle> Vehicles = new List<MVC.Models.Vehicle>();
            foreach (var item in Vehiclelist)
            {
                MVC.Models.Vehicle temp = new MVC.Models.Vehicle();
                temp.VehicleId = item.VehicleId;
                temp.Model =item.Model;
                temp.RegistrationNo = item.RegistrationNo;
                temp.DailyRate = item.DailyRate;
                Vehicles.Add(temp);
            }
            return View(Vehicles);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(MVC.Models.Vehicle vehicle)
        {
            Console.WriteLine("========== POST CREATE CALLED ==========");
            foreach (var error in ModelState)
            {
                Console.WriteLine(
                    $"FIELD: {error.Key} | " +
                    $"ERROR: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}"
                );
            }

            if (!ModelState.IsValid)
            {
                Console.WriteLine("MODEL STATE INVALID");
                return View(vehicle);
            }


            Console.WriteLine("MODEL STATE is VALID");
            DataAccess.Models.Vehicle temp = new DataAccess.Models.Vehicle();
            temp.VehicleId = vehicle.VehicleId;
            temp.Model=vehicle.Model;
            temp.RegistrationNo = vehicle.RegistrationNo; 
            temp.DailyRate = vehicle.DailyRate;

           bool status= _repo.AddVehicle(temp);
            if (!status){
                ModelState.AddModelError("", "Unable to add vehicle.");
                return View(vehicle);
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            if(!ModelState.IsValid) 
                return View();

            DataAccess.Models.Vehicle vehicle = _repo.GetVehicleById(id);
            MVC.Models.Vehicle temp = new MVC.Models.Vehicle();
            if (vehicle != null) { 
            temp.VehicleId = vehicle.VehicleId;
                temp.Model=vehicle.Model;
                temp.RegistrationNo = vehicle.RegistrationNo;
                temp.DailyRate = vehicle.DailyRate;
            }
            else
            {
                return View("Error");
            }
                return View(temp);
        }
        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            if(!ModelState.IsValid)
                return View("Error");

            bool status = _repo.DeleteVehicle(id);
            if (!status)
                return View("Error");

            return RedirectToAction("Index","Vehicle");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
          DataAccess.Models.Vehicle  vehicle = _repo.GetVehicleById(id);
            MVC.Models.Vehicle temp = new Models.Vehicle();
            if (vehicle != null)
            {
                temp .VehicleId = vehicle.VehicleId;
                temp .Model = vehicle.Model;
                temp .RegistrationNo = vehicle.RegistrationNo;
                temp .DailyRate = vehicle.DailyRate;
            }
            else
            {
                return View("Error");
            }
            return View(temp);

        }

        [HttpGet]
        public IActionResult Edit(int id) { 
         
            DataAccess.Models.Vehicle veh = _repo.GetVehicleById(id);
            MVC.Models.Vehicle temp = new Models.Vehicle();
            if (veh != null)
            {
                temp.VehicleId = veh.VehicleId;
                temp .Model = veh.Model;
                temp.RegistrationNo = veh.RegistrationNo;
                temp.DailyRate = veh.DailyRate;
            }
            else
            {
                return View("Error");
            }
            return View(temp);
        }
        [HttpPost]
        public IActionResult Edit(MVC.Models.Vehicle vehicle)
        {
            if (!ModelState.IsValid)
            {
                return View("Error");
            }
            
            DataAccess.Models.Vehicle temp = new DataAccess.Models.Vehicle();
            if (vehicle != null)
            {
                temp.VehicleId = vehicle.VehicleId;
                temp .Model = vehicle.Model;
                temp.RegistrationNo = vehicle.RegistrationNo;
                temp.DailyRate= vehicle.DailyRate;

            }
            else
            {
                return View("Error");
            }

            bool status = _repo.Update(temp);
            if (status)
            {
                return RedirectToAction("Index", "Vehicle");
            }
            else
            {
                return View("Error");
            }

        }

    }
}
