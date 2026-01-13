using FrontGeyindirme.ViewModels.Product;

namespace FrontGeyindirme.Services.Interfaces
{
    public interface IProductDetailsService
    {
        public Task<ProductDetailVM> GetProductDetailsAsync(int productId);
    }
}
