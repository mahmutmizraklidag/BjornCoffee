using BjornCoffee.Data;
using BjornCoffee.Entities;
using BjornCoffee.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BjornCoffee.Controllers
{
    public class CareerController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly IWebHostEnvironment _env;

        public CareerController(DatabaseContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        [Route("kariyer")]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost("kariyer")]
        public async Task<IActionResult> Index(JobApplication model, IFormFile? CvFilePath)
        {
            //var errors = ModelState.Where(x => x.Value.Errors.Count > 0)
            //           .Select(x => new { x.Key, x.Value.Errors })
            //           .ToList();
            if (!ModelState.IsValid)
                return View(model);

            // CV yükleme
            if (CvFilePath != null)
            {
                var uploadResult = await FileHelper.UploadCvAsync(CvFilePath, _env);

                if (uploadResult == "invalid")
                {
                    ModelState.AddModelError("", "CV sadece PDF veya Word formatında olmalıdır.");
                    return View(model);
                }

                model.CvFilePath = uploadResult;
            }

            _context.JobApplications.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Başvurunuz başarıyla alındı.";
            return RedirectToAction("Index");
        }
    }
}
