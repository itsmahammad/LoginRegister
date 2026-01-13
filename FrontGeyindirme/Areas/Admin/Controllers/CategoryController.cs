using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.Product;
using Microsoft.AspNetCore.Mvc;

namespace FrontGeyindirme.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly IProductCategoryService _productCategoryService;

        public CategoryController(IProductCategoryService productCategoryService)
        {
            _productCategoryService = productCategoryService;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _productCategoryService.GetAllCategoryNamesAsync();
            return View(categories);
        }

        [HttpPost]
        public async Task<IActionResult> Add(string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                await _productCategoryService.AddAsync(new ProductCategoryVM
                {
                    Name = name
                });
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _productCategoryService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var category = await _productCategoryService.GetByIdAsync(id);
            if (category == null) return NotFound();

            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProductCategoryVM categoryVM)
        {
            if (!string.IsNullOrWhiteSpace(categoryVM.Name))
            {
                await _productCategoryService.UpdateAsync(categoryVM);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
