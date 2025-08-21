using Microsoft.AspNetCore.Mvc;

namespace AdvancedRoutingDemo.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Message"] = "Welcome to the Products Page";
            return View();
        }

        [Route("products/{category}/{id:int}")]
        public IActionResult Details(string category, int id)
        {
            ViewData["Category"] = category;
            ViewData["ProductId"] = id;
            ViewData["Message"] = $"Product Details - Category: {category}, ID: {id}";
            return View();
        }
    }
}

    

