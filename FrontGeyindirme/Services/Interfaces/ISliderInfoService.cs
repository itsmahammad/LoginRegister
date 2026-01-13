using FrontGeyindirme.Models;
using FrontGeyindirme.ViewModels.SliderInfo;

namespace FrontGeyindirme.Services.Interfaces
{
    public interface ISliderInfoService
    {
        Task<SliderInfoVM> GetAllAsync();
    }
}
