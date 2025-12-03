using BjornCoffee.Data;
using Microsoft.AspNetCore.Mvc;

namespace BjornCoffee.Controllers
{
    public class ProductController : Controller
    {
        private readonly DatabaseContext _context;

        public ProductController(DatabaseContext context)
        {
            _context = context;
        }

        [Route("urunlerimiz/{id?}")]
        public IActionResult Index(int? id)
        {
            // Üst kategoriler (ParentId = 0 olanlar)
            ViewBag.ParentProducts = _context.Products
                .Where(x => x.ParentId == 0)
                .ToList();

            // Hangi tabın aktif olacağını view'e iletiyoruz
            ViewBag.ActiveParentId = id;

            // TÜM alt ürünler (ParentId != 0) - BURADA FİLTRE YOK
            var products = _context.Products
                .Where(x => x.ParentId != 0)
                .ToList();

            return View(products);
        }
    }
}
