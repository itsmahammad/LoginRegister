using FrontGeyindirme.ViewModels.Product;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FrontGeyindirme.Services.Interfaces
{
    public interface IProductCategoryService
    {
        Task<IEnumerable<ProductCategoryVM>> GetAllCategoryNamesAsync();
        Task<ProductCategoryVM?> GetByIdAsync(int id);

        Task AddAsync(ProductCategoryVM categoryVM);

        Task UpdateAsync(ProductCategoryVM categoryVM);

        Task DeleteAsync(int id);
        Task<SelectList> GetAllCategoriesAsync();
    }
}
