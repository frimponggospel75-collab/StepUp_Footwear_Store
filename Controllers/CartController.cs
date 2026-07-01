using Microsoft.AspNetCore.Mvc;

namespace StepUp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Products");
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}