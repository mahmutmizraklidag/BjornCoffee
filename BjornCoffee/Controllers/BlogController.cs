using BjornCoffee.Data;
using Microsoft.AspNetCore.Mvc;

namespace BjornCoffee.Controllers
{
    public class BlogController : Controller
    {
        private readonly DatabaseContext _context;

        public BlogController(DatabaseContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = _context.Blogs.ToList();
            return View(model);
        }
        [HttpGet("blog/{slug}")]
        public IActionResult Detail(string slug)
        {
            var blogPost = _context.Blogs.FirstOrDefault(b => b.Slug == slug);
            return View(blogPost);
        }
    }
}
