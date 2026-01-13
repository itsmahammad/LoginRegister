using Microsoft.AspNetCore.Mvc;

namespace FrontGeyindirme.ViewComponents
{
    public class ExpertsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
