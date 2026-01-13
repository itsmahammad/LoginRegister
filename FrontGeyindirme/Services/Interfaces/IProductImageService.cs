using FrontGeyindirme.ViewModels.Product;

namespace FrontGeyindirme.Services.Interfaces
{
    public interface IProductImageService
    {
        public Task<IEnumerable<ProductImageVM>> GetAllProductImagesByProductIdAsync();
    }
}
