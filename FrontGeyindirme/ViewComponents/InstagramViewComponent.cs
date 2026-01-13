using Microsoft.AspNetCore.Mvc;

namespace FrontGeyindirme.ViewComponents
{
    public class InstagramViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}
