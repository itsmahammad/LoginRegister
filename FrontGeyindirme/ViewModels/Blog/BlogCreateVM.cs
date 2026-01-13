using System.ComponentModel.DataAnnotations;

namespace FrontGeyindirme.ViewModels.Blog
{
    public class BlogCreateVM
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public IFormFile MainImage { get; set; }

        public List<IFormFile>? GalleryImages { get; set; }
    }

}
