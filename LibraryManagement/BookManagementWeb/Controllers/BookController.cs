using BookManagementWeb.Models;
using DataAccessLayer.Models;
using DataAccessLayer.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Tasks;

namespace BookManagementWeb.Controllers
{
    [Authorize]
    public class BookController : Controller
    {
        private readonly IBookRepo _bookRepo;

        public BookController(IBookRepo bookRepo)
        {
            _bookRepo = bookRepo;
        }
        public IActionResult Index()
        {
            var books = _bookRepo.GetAllBooks();
            return View(books);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Models.Book book)
        {
            if (ModelState.IsValid)
            {
                var b = new DataAccessLayer.Models.Book()
                {
                    BookId = book.BookId,
                    ISBN = book.ISBN,
                    Author = book.Author,
                    Title = book.Title,
                };
                _bookRepo.Add(b);
                return RedirectToAction("Index");
            }

            return View(book);
        }

       
        public IActionResult Delete(int id)
        {
            var book = _bookRepo.GetByID(id);
            if (book == null) {
                return View("Error");
            }
            var v = new Models.Book()
            {
                BookId=book.BookId,
                Title = book.Title,
                Author = book.Author,
                ISBN=book.ISBN,
            };
            return View(v);
        }

        [HttpPost,ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {

            bool status = _bookRepo.Delete(id);
            {
                if (!status)
                {
                    return View("error");
                }

                return RedirectToAction("Index");
            }


        }

        public IActionResult Details(int id)
        {
            var book= _bookRepo.GetByID(id);
            if (book == null)
            {
                return View("Error");
            }
            var v = new Models.Book()
            {
                BookId = book.BookId,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
            };
            return View(v); 
        }

    }
}
