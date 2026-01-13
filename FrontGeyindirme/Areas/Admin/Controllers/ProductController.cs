using FrontGeyindirme.Services;
using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.Product;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FrontGeyindirme.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IProductService _ProductService;
        private readonly IProductCategoryService _productCategoryService;
        public ProductController(IProductService productService, IProductCategoryService productCategoryService, IProductDetailsService productDetailsService)
        {
            _ProductService = productService;
            _productCategoryService = productCategoryService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _ProductService.GetAllProductsAdminAsync();
            return View(products);
        }
        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateVM product)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _productCategoryService.GetAllCategoriesAsync();
                return View(product);
            }
            if (ModelBinderAttribute.Equals(product.Images, null) || product.Images.Count == 0)
            {
                ModelState.AddModelError("Images", "Please upload at least one image.");
                ViewBag.Categories = await _productCategoryService.GetAllCategoriesAsync();
                return View(product);
            }

            await _ProductService.CreateProductAsync(product);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _productCategoryService.GetAllCategoriesAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _ProductService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _ProductService.GetProductDetailAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _ProductService.GetUpdateVMAsync(id);
            if (product == null) return NotFound();

            var categories = await _productCategoryService.GetAllCategoriesAsync();
            ViewBag.Categories = categories;

            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProductUpdateVM vm)
        {

            if (!string.IsNullOrEmpty(Request.Form["imagesToDeleteInput"]))
            {
                var deleteStr = Request.Form["imagesToDeleteInput"].ToString();
                vm.ImagesToDelete = deleteStr
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => int.Parse(s.Trim()))
                    .ToList();
            }

            if (!ModelState.IsValid)
            {
                var categories = await _productCategoryService.GetAllCategoriesAsync();
                ViewBag.Categories = categories;
                return View(vm);
            }

            try
            {
                await _ProductService.UpdateProductAsync(vm);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error updating product: {ex.Message}");
                var categories = await _productCategoryService.GetAllCategoriesAsync();
                ViewBag.Categories = categories;
                return View(vm);
            }
        }

    }
}
