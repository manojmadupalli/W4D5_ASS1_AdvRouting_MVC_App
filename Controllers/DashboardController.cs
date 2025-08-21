using Microsoft.AspNetCore.Mvc;

namespace AdvancedRoutingDemo.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index(string role)
        {
            if (role?.ToLower() == "admin")
                ViewData["Message"] = "Welcome Admin! Here’s your dashboard.";
            else
                ViewData["Message"] = "Welcome User! Here’s your dashboard.";
            return View();
        }
    }
}

