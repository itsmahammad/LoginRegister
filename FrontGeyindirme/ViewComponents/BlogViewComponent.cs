using Microsoft.AspNetCore.Mvc;

namespace FrontGeyindirme.ViewComponents
{
    public class BlogViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}
