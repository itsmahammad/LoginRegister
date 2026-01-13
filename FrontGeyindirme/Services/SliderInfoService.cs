using FrontGeyindirme.Data;
using FrontGeyindirme.Models;
using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.SliderInfo;
using Microsoft.EntityFrameworkCore;

namespace FrontGeyindirme.Services
{
    public class SliderInfoService : ISliderInfoService
    {
        private readonly AppDbContext _context;
        public SliderInfoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SliderInfoVM> GetAllAsync()
        {
            var sliderInfo = await _context.SliderInfos.Select(m => new SliderInfoVM
            {
                Title = m.Title,
                Description = m.Description,
                SignatureImgUrl = m.SignatureImgUrl
            }).FirstOrDefaultAsync();
            return sliderInfo;
        }
    }
}
