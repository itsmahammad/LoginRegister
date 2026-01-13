using FrontGeyindirme.Data;
using FrontGeyindirme.Models;
using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.Product;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FrontGeyindirme.Services
{
    public class ProductCategoryService : IProductCategoryService
    {
        private readonly AppDbContext _context;
        public ProductCategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductCategoryVM>> GetAllCategoryNamesAsync()
        {
            return await _context.ProductCategories
                .Select(c => new ProductCategoryVM
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync();
        }

        public async Task<ProductCategoryVM?> GetByIdAsync(int id)
        {
            var category = await _context.ProductCategories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) return null;

            return new ProductCategoryVM
            {
                Id = category.Id,
                Name = category.Name
            };
        }

        public async Task AddAsync(ProductCategoryVM categoryVM)
        {
            var entity = new ProductCategory
            {
                Name = categoryVM.Name
            };

            await _context.ProductCategories.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ProductCategoryVM categoryVM)
        {
            var category = await _context.ProductCategories
                .FirstOrDefaultAsync(c => c.Id == categoryVM.Id);

            if (category == null) return;

            category.Name = categoryVM.Name;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _context.ProductCategories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) return;

            _context.ProductCategories.Remove(category);
            await _context.SaveChangesAsync();
        }

        public async Task<SelectList> GetAllCategoriesAsync()
        {
            var categories = await _context.ProductCategories
                .Select(c => new { c.Id, c.Name })
                .ToListAsync();
            
            if (categories == null || categories.Count == 0)
                return new SelectList(new List<object>(), "Id", "Name");
            
            return new SelectList(categories, "Id", "Name");
        }
    }
}
