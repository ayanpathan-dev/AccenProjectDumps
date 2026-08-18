using LHM.DataAccess.Models;
using LHM.Service;
using LHM.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LHM.Web.Controllers
{
    [Authorize]
    public class AppointmentController : Controller
    {
        private readonly ILHMService service;

        public AppointmentController(ILHMService service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            var appointments = service.GetAllAppointmentList();
            return View(appointments);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Patients = new SelectList(service.GetAllPatients(), "PatientId", "PatientName");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                service.AddAppointment(appointment);
                return RedirectToAction("Index");
            }

            ViewBag.Patients = new SelectList(service.GetAllPatients(), "PatientId", "PatientName");
            return View(appointment);
        }
    }
}