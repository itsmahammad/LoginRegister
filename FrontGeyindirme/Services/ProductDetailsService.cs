using FrontGeyindirme.Data;
using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.Product;
using Microsoft.EntityFrameworkCore;

namespace FrontGeyindirme.Services
{
    public class ProductDetailsService : IProductDetailsService
    {
        private readonly AppDbContext _context;

        public ProductDetailsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProductDetailVM> GetProductDetailsAsync(int productId)
        {
            var product = await _context.Products
        .Include(p => p.ProductCategory)
        .Include(p => p.ProductImages)
        .FirstOrDefaultAsync(p => p.Id == productId);
            return product is null ? null : new ProductDetailVM
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryName = product.ProductCategory.Name,
                ImageUrls = product.ProductImages
                    .Select(pi => new ProductImageVM
                    {
                        ImageUrl = pi.ImageUrl,
                        IsMain = pi.IsMain
                    })
                    .ToList()
            };
        }
    }
}
