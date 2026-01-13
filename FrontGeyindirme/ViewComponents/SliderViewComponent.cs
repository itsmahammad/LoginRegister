using Microsoft.AspNetCore.Mvc;

namespace FrontGeyindirme.ViewComponents
{
    public class SliderViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}