using BookManagementWeb.Models;
using DataAccessLayer.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookManagementWeb.Controllers
{
    [Authorize]
    public class IssueRecordController : Controller
    {
        private readonly IBookRepo _bookRepo;
        public IssueRecordController(IBookRepo bookRepo)
        {
            _bookRepo = bookRepo;
        }

        public IActionResult Index()
        {
            var issues = _bookRepo.GetAllIssueRecords();
            return View(issues);
        }
        [HttpGet]
        public IActionResult Create()
        {
            var books = _bookRepo.GetAllBooks();
            Console.WriteLine(books.Count);
            ViewBag.Books =new SelectList(_bookRepo.GetAllBooks(),"BookId", "Title");
            return View();
        }


        [HttpPost]
        public IActionResult Create(IssueRecord issueRecord)
        {
            if (!ModelState.IsValid)
            {
                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        Console.WriteLine($"{item.Key} : {error.ErrorMessage}");
                    }
                }

                ViewBag.Books = new SelectList(_bookRepo.GetAllBooks(), "BookId", "Title");
                return View(issueRecord);
            }

            var entity = new DataAccessLayer.Models.IssueRecord
            {
                BookId = issueRecord.BookId,
                IssueDate = issueRecord.IssueDate
            };

            bool status = _bookRepo.AddIssueRecord(entity);

            if (!status)
                return View("Error");

            return RedirectToAction(nameof(Index));
        }
    }
}
