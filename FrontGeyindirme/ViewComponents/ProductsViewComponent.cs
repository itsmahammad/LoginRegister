using FrontGeyindirme.Models;
using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.Product;
using Microsoft.AspNetCore.Mvc;

namespace FrontGeyindirme.ViewComponents
{
    public class ProductsViewComponent : ViewComponent
    {
        private readonly IProductCategoryService _productCategoryService;
        private readonly IProductService _productService;
        private readonly IProductImageService _productImageService;
        public ProductsViewComponent(IProductCategoryService productCategoryService,
                                     IProductService productService,
                                     IProductImageService productImageService)
        {
            _productCategoryService = productCategoryService;
            _productService = productService;
            _productImageService = productImageService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _productCategoryService.GetAllCategoryNamesAsync();
            var products = await _productService.GetAllProductsAsync();
            var productImages = await _productImageService.GetAllProductImagesByProductIdAsync();


            var model = new ProductsVMVC
            {
                Categories = categories,
                Products = products,
                ProductImages = productImages
            };

            return View(model);
        }
    }

    public class ProductsVMVC
    {
        public IEnumerable<ProductCategoryVM> Categories { get; set; }
        public IEnumerable<ProductUIVM> Products { get; set; }
        public IEnumerable<ProductImageVM> ProductImages { get; set; }
    }
}
