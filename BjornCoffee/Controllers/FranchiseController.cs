using BjornCoffee.Data;
using BjornCoffee.Entities;
using BjornCoffee.Models;
using BjornCoffee.WEB.Tools;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Evaluation;
using Microsoft.EntityFrameworkCore;

namespace BjornCoffee.Controllers
{
    public class FranchiseController : Controller
    {
        private readonly DatabaseContext _context;

        public FranchiseController(DatabaseContext context)
        {
            _context = context;
        }
        [Route("bayimiz-olun")]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> IndexAsync(Franchise franchise)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Franchises.Add(franchise);
                    int result = await _context.SaveChangesAsync();

                    if (result > 0)
                    {
                        var temp = MailTemplates.FranchiseTemplate(franchise);
                        MailSender mailSender = new MailSender();
                        await mailSender.SendMailAsync(franchise.Email, "Bjorn Coffee Franchise Başvurusu", temp, franchise.Name);

                        var adminTemp = MailTemplates.FranchiseAdminTemplate(franchise);
                        var emails = DataRequestModel.SiteSetting.InfoMail
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();
                        foreach (var email in emails)
                        {
                            // Mail gönderme işlemi

                            await mailSender.SendMailAsync(email, "Bjorn Coffee Franchise Başvurusu", adminTemp, franchise.Name);
                        }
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
