using FrontGeyindirme.Models;

namespace FrontGeyindirme.ViewModels.Product
{
    public class ProductUpdateVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }

        public List<int> ImagesToDelete { get; set; } = new();
        public List<IFormFile> NewImages { get; set; } = new();
        public int? MainImageId { get; set; }

        public List<ProductImageVM> ExistingImages { get; set; } = new();
        public List<ProductCategory> Categories { get; set; } = new();
    }

}
