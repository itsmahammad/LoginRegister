using FrontGeyindirme.Data;
using FrontGeyindirme.Models;
using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.Slider;
using Microsoft.EntityFrameworkCore;

namespace FrontGeyindirme.Services
{

    public class SliderService : ISliderService
    {
        private readonly AppDbContext _context;
        private readonly IFileService _fileService;
        public SliderService(AppDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task CreateAsync(SliderCreateVM model)
        {
            if (model.Image == null)
                throw new ArgumentNullException(nameof(model.Image), "Slider image cannot be null");

            var uniqueFileName = _fileService.GenerateUniqueFileName(model.Image.FileName);
            var path = _fileService.GeneratePathForFile("assets/img", uniqueFileName);
            await _fileService.UploadAsync(model.Image, path);

            var slider = new Slider
            {
                ImageUrl = uniqueFileName
            };

            _context.Sliders.Add(slider);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var slider = await _context.Sliders.FirstOrDefaultAsync(s => s.Id == id);
            string path = _fileService.GeneratePathForFile("assets/img", slider.ImageUrl);
            _fileService.Delete(path);
            _context.Sliders.Remove(slider);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<SliderVM>> GetAllAdminAsync()
        {
            var sliders = await _context.Sliders.Select(m => new SliderVM
            {
                Id = m.Id,
                ImageUrl = m.ImageUrl
            }).ToListAsync();
            return sliders;
        }

        public async Task<IEnumerable<SliderUIVM>> GetAllAsync()
        {
            var sliders = await _context.Sliders.Select(m => new SliderUIVM
            {
                ImageUrl = m.ImageUrl
            }).ToListAsync();
            return sliders;
        }

        public async Task<SliderUpdateVM> GetUpdateModelAsync(int id)
        {
            var slider = await _context.Sliders.FindAsync(id);
            if (slider == null)
                throw new KeyNotFoundException("Slider not found");

            return new SliderUpdateVM
            {
                Id = slider.Id,
                ExistingImageUrl = slider.ImageUrl
            };
        }

        public async Task UpdateAsync(SliderUpdateVM model)
        {
            var slider = await _context.Sliders.FindAsync(model.Id);
            if (slider == null)
                throw new KeyNotFoundException("Slider not found");

            if (model.Image != null)
            {
                var oldPath = _fileService.GeneratePathForFile("assets/img", slider.ImageUrl);
                _fileService.Delete(oldPath);

                var uniqueFileName = _fileService.GenerateUniqueFileName(model.Image.FileName);
                var newPath = _fileService.GeneratePathForFile("assets/img", uniqueFileName);
                await _fileService.UploadAsync(model.Image, newPath);

                slider.ImageUrl = uniqueFileName;
            }

            await _context.SaveChangesAsync();

        }
    }
}
