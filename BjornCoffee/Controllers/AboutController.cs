using Microsoft.AspNetCore.Mvc;

namespace BjornCoffee.Controllers
{
    public class AboutController : Controller
    {
        [Route("hakkimizda")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
