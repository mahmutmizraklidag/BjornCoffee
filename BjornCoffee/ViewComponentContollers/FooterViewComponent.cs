using Microsoft.AspNetCore.Mvc;

namespace BjornCoffee.ViewComponentContollers
{
    public class FooterViewComponent :ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
