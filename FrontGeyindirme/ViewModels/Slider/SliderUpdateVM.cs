namespace FrontGeyindirme.ViewModels.Slider
{
    public class SliderUpdateVM
    {
        public int Id { get; set; }
        public IFormFile? Image { get; set; }
        public string ExistingImageUrl { get; set; } = null!;
    }
}
