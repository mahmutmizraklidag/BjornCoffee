using Microsoft.AspNetCore.Mvc;

namespace BjornCoffee.ViewComponentContollers
{
    public class NavbarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
