using DataAccess.Models;
using DataAccess.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using VISApp.Models;

namespace VISApp.Controllers
{
    public class VoterController : Controller
    {
        private readonly IVISRepo _repo;
        public VoterController(IVISRepo repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("emailid") == null)
            {
                return RedirectToAction("Index", "Admin");
            }
            List<DataAccess.Models.Voter> voterlist =_repo.GetVoterList();
            List<VISApp.Models.Voter> voters = new List<VISApp.Models.Voter>();
            foreach (var item in voterlist)
            {
                VISApp.Models.Voter temp = new VISApp.Models.Voter();
                temp.VoterId = item.VoterId;
                temp.VoterName = item.VoterName;
                temp.Gender = item.Gender;
                temp.Age = item.Age;
                temp.Dob = item.Dob;
                temp.City = item.City;
                temp.EmailId = item.EmailId;
                temp.PhoneNumber = item.PhoneNumber;
                voters.Add(temp);
            }
            return View(voters);

        }
        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("emailid") == null)
                return RedirectToAction("Index", "Admin");

            List<DataAccess.Models.City> cities = _repo.GetAllCities();
            List<SelectListItem> list = new List<SelectListItem>();
            foreach(var item in cities)
            {
                SelectListItem selectListItem = new SelectListItem();
                selectListItem.Text = item.Name;
                list.Add(selectListItem);
            }
            ViewBag.Cities=list;

            return View();
        }

        [HttpPost]
        public IActionResult Create(VISApp.Models.Voter voter)
        {
            if (HttpContext.Session.GetString("emailid") == null)
                return RedirectToAction("Index", "Admin");

            if (ModelState.IsValid)
            {
                DataAccess.Models.Voter temp = new DataAccess.Models.Voter();
                temp.VoterId = voter.VoterId;
                temp.VoterName = voter.VoterName;
                temp.Gender = voter.Gender;
                temp.Age = voter.Age;
                temp.Dob = voter.Dob;
                temp.City = voter.City;
                temp.EmailId= voter.EmailId;
                temp.PhoneNumber = voter.PhoneNumber;
                bool result = _repo.AddVoter(temp);
                if (!result)
                {
                    View("Error");
                }

            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Console.WriteLine("In Httpget edit");  
            if(HttpContext.Session.GetString("emailid") == null)
            {
                Console.WriteLine("error of http.session.getstring");
                return RedirectToAction("Index", "Admin");
            }
                DataAccess.Models.Voter find =_repo.FindByPK(id);
            VISApp.Models.Voter temp = new VISApp.Models.Voter();
            if (find != null)
            {
                temp.VoterId = find.VoterId;
                temp.VoterName = find.VoterName;
                temp.Gender = find.Gender;
                temp.Age = find.Age;
                temp.Dob = find.Dob;
                temp.City = find.City;
                temp.EmailId = find.EmailId;
                temp.PhoneNumber = find.PhoneNumber;
            }
            else
            {
                return View("Error");
            }
            return View(temp);
        }

        [HttpPost]
        public IActionResult Edit(VISApp.Models.Voter voter)
        {
            if (HttpContext.Session.GetString("emailid") == null)
            { return RedirectToAction("Index", "Admin"); }

            DataAccess.Models.Voter temp = new DataAccess.Models.Voter();
            temp.VoterId = voter.VoterId;
            temp.VoterName = voter.VoterName;
            temp.Gender = voter.Gender;
            temp.Age = voter.Age;
            temp.Dob = voter.Dob;
            temp.City = voter.City;
            temp.EmailId = voter.EmailId;
            temp.PhoneNumber = voter.PhoneNumber;

            bool result =_repo.UpdateVoter(temp);
            if(!result) 
                View("Error");

            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("emailid") == null)
            {
                return RedirectToAction("Index", "Admin");
            }

            DataAccess.Models.Voter find = _repo.FindByPK(id);
            VISApp.Models.Voter temp = new VISApp.Models.Voter();
            if (find != null)
            {
                temp.VoterId = find.VoterId;
                temp.VoterName = find.VoterName;
                temp.Gender = find.Gender;
                temp.Age = find.Age;
                temp.Dob = find.Dob;
                temp.City = find.City;
                temp.EmailId = find.EmailId;
                temp.PhoneNumber = find.PhoneNumber;
            }
            else
            {
                return View("Error");
            }
            return View(temp);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("emailid") == null)
                return RedirectToAction("Index", "Admin");


            DataAccess.Models.Voter find = _repo.FindByPK(id);
            VISApp.Models.Voter temp = new VISApp.Models.Voter();
                if(find != null) 
                {
                temp.VoterId = find.VoterId;
                temp.VoterName = find.VoterName;
                temp.Gender = find.Gender;
                temp.Age = find.Age;
                temp.Dob = find.Dob;
                temp.City = find.City;
                temp.EmailId = find.EmailId;
                temp.PhoneNumber = find.PhoneNumber;
            }
            else { return View("Error"); }  
                return View(temp);
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirm(int id)
        {
            if (HttpContext.Session.GetString("emailid") == null)
                return RedirectToAction("Index", "Admin");

            bool result =_repo.DeleteVoter(id);

            if(!result)
                return View("Error");

            return RedirectToAction("Index");
        }

    }
}
