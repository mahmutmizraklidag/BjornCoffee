using BjornCoffee.Data;
using BjornCoffee.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BjornCoffee.Controllers
{
    public class ContactController : Controller
    {
        private readonly DatabaseContext _context;

        public ContactController(DatabaseContext context)
        {
            _context = context;
        }
        [Route("iletisim")]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(ContactForm entity)
        {


            if (ModelState.IsValid)
            {
                try
                {
                    _context.ContactForms.Add(entity);
                    int result = await _context.SaveChangesAsync();

                    if (result > 0)
                    {
                        return Json(new { success = true, message = "Mesajınız gönderildi." });
                    }
                }
                catch
                {
                    return Json(new { success = false, message = "Hata oluştu!" });
                }
            }
            return Json(new { success = false, message = "Form bilgileri hatalı!" });
        }
    }
}
