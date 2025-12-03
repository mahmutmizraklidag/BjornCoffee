using BjornCoffee.Data;
using Microsoft.AspNetCore.Mvc;

namespace BjornCoffee.Controllers
{
    public class BranchesController : Controller
    {
        private readonly DatabaseContext _context;
public BranchesController(DatabaseContext context)
        {
            _context = context;
        }
        [Route("subelerimiz")]
        public IActionResult Index()
        {
            var model = _context.Branches.ToList();
            return View(model);
        }
    }
}
