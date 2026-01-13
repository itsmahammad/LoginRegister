using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.Slider;
using Microsoft.AspNetCore.Mvc;

namespace FrontGeyindirme.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly ISliderService _sliderService;
        public SliderController(ISliderService sliderService)
        {
            _sliderService = sliderService;
        }
        public async Task<IActionResult> Index()
        {
            var sliders = await _sliderService.GetAllAdminAsync();
            return View(sliders);
        }
        [HttpPost]
        public async Task<IActionResult> Add(IFormFile image)
        {
            if (image == null || image.Length == 0) {
                TempData["Error"] = "Please select an image.";
                return RedirectToAction("Index");
            }
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }
            await _sliderService.CreateAsync(new ViewModels.Slider.SliderCreateVM { Image = image });
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _sliderService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _sliderService.GetUpdateModelAsync(id);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, IFormFile? image)
        {
            var updateModel = new SliderUpdateVM
            {
                Id = id,
                Image = image
            };

            await _sliderService.UpdateAsync(updateModel);

            return RedirectToAction("Index");
        }


    }
}
