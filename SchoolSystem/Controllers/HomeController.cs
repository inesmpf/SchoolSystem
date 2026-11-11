using Microsoft.AspNetCore.Mvc;

namespace SchoolSystem.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public IActionResult Index()
        {
            return View();
        }
    }
}