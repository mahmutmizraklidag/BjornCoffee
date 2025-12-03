using System.Diagnostics;
using BjornCoffee.Models;
using Microsoft.AspNetCore.Mvc;

namespace BjornCoffee.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        [Route("404")]
        public IActionResult NotFound()
        {
            return View();
        }
    }
}
