using FrontGeyindirme.ViewModels.Product;

namespace FrontGeyindirme.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductUIVM>> GetAllProductsAsync();
        Task<IEnumerable<ProductVM>> GetAllProductsAdminAsync();
        Task<ProductCreateVM> CreateProductAsync(ProductCreateVM product);
        Task DeleteAsync(int id);
        Task<ProductDetailVM> GetProductDetailAsync(int id);
        Task<ProductUpdateVM> UpdateProductAsync(ProductUpdateVM vm);
        Task<ProductUpdateVM> GetUpdateVMAsync(int productId);
    }
}
