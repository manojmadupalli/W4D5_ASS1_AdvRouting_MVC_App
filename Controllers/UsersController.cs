using Microsoft.AspNetCore.Mvc;

namespace AdvancedRoutingDemo.Controllers
{
    public class UsersController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Message"] = "Welcome to the Users Page!";
            return View();
        }
        public IActionResult Orders(string username)
        {
            ViewData["Username"] = username;
            ViewData["Message"] = $"Orders for user: {username}";
            return View();
        }
    }
}
