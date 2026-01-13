using FrontGeyindirme.Data;
using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.Product;
using Microsoft.EntityFrameworkCore;

namespace FrontGeyindirme.Services
{
    public class ProductImageService : IProductImageService
    {
        private readonly AppDbContext _context;
        public ProductImageService(AppDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<ProductImageVM>> GetAllProductImagesByProductIdAsync()
        {
            var images = await _context.ProductImages
                .Select(pi => new ProductImageVM
                {
                    Id = pi.Id,
                    ImageUrl = pi.ImageUrl,
                    ProductId = pi.ProductId,
                    IsMain = pi.IsMain
                })
                .ToListAsync();

            return images;
        }

    }
}
