using System.ComponentModel.DataAnnotations;

namespace FrontGeyindirme.ViewModels.Slider
{
    public class SliderCreateVM
    {
        [Required(ErrorMessage = "Zəhmət olmasa şəkil seçin")]
        public IFormFile Image { get; set; }
    }
}
