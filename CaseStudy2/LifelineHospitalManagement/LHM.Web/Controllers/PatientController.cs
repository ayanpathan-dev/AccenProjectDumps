using LHM.DataAccess.Models;
using LHM.Service;
using LHM.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LHM.Web.Controllers
{
    [Authorize]
    public class PatientController : Controller
    {
        private readonly ILHMService service;

        public PatientController(ILHMService service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            var patients = service.GetAllPatients();
            return View(patients);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Patient patient)
        {
            if (ModelState.IsValid)
            {
                service.AddPatient(patient);
                return RedirectToAction("Index");
            }

            return View(patient);
        }

        public IActionResult Details(int id)
        {
            var patient = service.GetPatientById(id);

            if (patient == null)
                return NotFound();

            return View(patient);
        }
    }
}