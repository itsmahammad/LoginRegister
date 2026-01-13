using FrontGeyindirme.Models;
using FrontGeyindirme.ViewModels.Slider;

namespace FrontGeyindirme.Services.Interfaces
{
    public interface ISliderService
    {
        Task<IEnumerable<SliderUIVM>> GetAllAsync();
        Task<IEnumerable<SliderVM>> GetAllAdminAsync();
        Task CreateAsync(SliderCreateVM model);
        Task DeleteAsync(int id);
        Task UpdateAsync(SliderUpdateVM model);
        Task<SliderUpdateVM> GetUpdateModelAsync(int id);
    }
}
