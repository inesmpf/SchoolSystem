using Microsoft.AspNetCore.Mvc;
using SchoolSystem.Models;
using System.Diagnostics;

namespace SchoolSystem.Controllers
{
    public class ErrorsController : Controller
    {
        // GET: Errors/Error
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }


        // GET: error/404
        [Route("error/404")]
        public IActionResult Error404()
        {
            return View();
        }
    }
}