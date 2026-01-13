using System.ComponentModel.DataAnnotations;

namespace FrontGeyindirme.ViewModels.Product
{
    public class ProductCreateVM
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public List<IFormFile> Images { get; set; } = new List<IFormFile>();
    }
}
