using FrontGeyindirme.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FrontGeyindirme.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductDetailsService _productService;

        public ProductController(IProductDetailsService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await _productService.GetProductDetailsAsync(id);
            if (model == null) return NotFound();
            return View(model);
        }
    }
}
