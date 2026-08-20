using DataAccess.Repository;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using System.Security.Claims;

namespace MVC.Controllers
{
    public class AccountController : Controller
    {
        readonly IHotelRepo _repo;
        public AccountController(IHotelRepo repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(User user)
        {
            if(!ModelState.IsValid) 
                return View(user);

           DataAccess.Model.User temp = _repo.ValidateUser(user.Username,user.Password);
            if (temp != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name,user.Username)
                };

                var identity = new ClaimsIdentity(claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme, principal);
                return RedirectToAction("Index", "Room");
            }
            return View(user);
        }
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
}
