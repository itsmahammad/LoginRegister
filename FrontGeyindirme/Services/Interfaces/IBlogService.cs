using FrontGeyindirme.Models;
using FrontGeyindirme.ViewModels.Blog;

namespace FrontGeyindirme.Services.Interfaces
{
    public interface IBlogService
    {
        Task<IEnumerable<BlogVM>> GetAllAsync(int? take = null);
        Task<BlogDetailVM?> GetById(int? id);
        Task CreateAsync(BlogCreateVM model);
        Task DeleteAsync(int id);
    }
}
