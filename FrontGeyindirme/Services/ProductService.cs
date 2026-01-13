using FrontGeyindirme.Data;
using FrontGeyindirme.Models;
using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.Product;
using Microsoft.EntityFrameworkCore;
using NuGet.ContentModel;

namespace FrontGeyindirme.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly IFileService _fileService;
        private readonly IProductCategoryService _productCategoryService;
        public ProductService(AppDbContext context, IFileService fileService, IProductCategoryService productCategoryService)
        {
            _context = context;
            _fileService = fileService;
            _productCategoryService = productCategoryService;
        }

        public async Task<ProductCreateVM> CreateProductAsync(ProductCreateVM product)
        {
            List<ProductImage> images = new List<ProductImage>();
            foreach (var image in product.Images)
            {
                var fileName = _fileService.GenerateUniqueFileName(image.FileName);
                var filePath = _fileService.GeneratePathForFile("assets/img/", fileName);
                await _fileService.UploadAsync(image, filePath);
                images.Add(new ProductImage
                {
                    ImageUrl = fileName,
                });
            }
            images.FirstOrDefault().IsMain = true;
            Product newProduct = new Product
            {
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                ProductCategoryId = product.CategoryId,
                ProductImages = images
            };
            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                throw new Exception("Product not found");

            foreach (var image in product.ProductImages)
            {
                var path = Path.Combine("assets/img", image.ImageUrl);
                _fileService.Delete(path); 
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }


        public async Task<IEnumerable<ProductVM>> GetAllProductsAdminAsync()
        {
            return await _context.Products.Include(p => p.ProductCategory).Include(p => p.ProductImages)
                .Select(p => new ProductVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryName = p.ProductCategory.Name,
                    ImageUrl = p.ProductImages != null && p.ProductImages.Any() 
                        ? (p.ProductImages.FirstOrDefault(pi => pi.IsMain) != null 
                            ? p.ProductImages.FirstOrDefault(pi => pi.IsMain).ImageUrl 
                            : p.ProductImages.First().ImageUrl)
                        : "placeholder.png"
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductUIVM>> GetAllProductsAsync()
        {
            return await _context.Products
                .Select(p => new ProductUIVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.ProductCategoryId,
                    CategoryName = p.ProductCategory.Name,
                    ImageUrl = p.ProductImages != null && p.ProductImages.Any() 
                        ? (p.ProductImages.FirstOrDefault(pi => pi.IsMain) != null 
                            ? p.ProductImages.FirstOrDefault(pi => pi.IsMain).ImageUrl 
                            : p.ProductImages.First().ImageUrl)
                        : "placeholder.png"
                })
                .ToListAsync();
        }

        public async Task<ProductDetailVM> GetProductDetailAsync(int id)
        {
            var product = await _context.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductDetailVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    CategoryName = p.ProductCategory.Name,
                    ImageUrls = p.ProductImages != null
                        ? p.ProductImages
                            .Select(pi => new ProductImageVM
                            {
                                ImageUrl = pi.ImageUrl,
                                IsMain = pi.IsMain
                            })
                            .ToList()
                        : new List<ProductImageVM>()
                })
                .FirstOrDefaultAsync(); 
            return product;
        }

        public async Task<ProductUpdateVM> GetUpdateVMAsync(int productId)
        {
            var product = await _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null) return null;

            return new ProductUpdateVM
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.ProductCategoryId,
                ExistingImages = product.ProductImages
                    .Select(pi => new ProductImageVM
                    {
                        Id = pi.Id,
                        ImageUrl = pi.ImageUrl,
                        IsMain = pi.IsMain
                    })
                    .ToList()
            };
        }

        public async Task<ProductUpdateVM> UpdateProductAsync(ProductUpdateVM vm)
        {
            var product = await _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.Id == vm.Id);

            if (product == null) throw new Exception("Product not found");

            product.Name = vm.Name;
            product.Price = vm.Price;
            product.Description = vm.Description;
            product.ProductCategoryId = vm.CategoryId;


            if (vm.ImagesToDelete?.Any() == true)
            {
                var imagesToDelete = product.ProductImages
                    .Where(pi => vm.ImagesToDelete.Contains(pi.Id))
                    .ToList();

                foreach (var img in imagesToDelete)
                {
                    _fileService.Delete(Path.Combine("assets/img", img.ImageUrl));
                    product.ProductImages.Remove(img);
                }
            }


            if (vm.NewImages?.Any() == true)
            {
                foreach (var image in vm.NewImages)
                {
                    var fileName = _fileService.GenerateUniqueFileName(image.FileName);
                    var filePath = _fileService.GeneratePathForFile("assets/img/", fileName);
                    await _fileService.UploadAsync(image, filePath);

                    product.ProductImages.Add(new ProductImage { ImageUrl = fileName });
                }
            }


            if (vm.MainImageId.HasValue)
            {
                foreach (var img in product.ProductImages)
                    img.IsMain = img.Id == vm.MainImageId.Value;
            }
            else if (product.ProductImages.Any())
            {
                foreach (var img in product.ProductImages) img.IsMain = false;
                product.ProductImages.First().IsMain = true;
            }

            await _context.SaveChangesAsync();


            vm.ExistingImages = product.ProductImages
                .Select(pi => new ProductImageVM
                {
                    Id = pi.Id,
                    ImageUrl = pi.ImageUrl,
                    IsMain = pi.IsMain
                }).ToList();

            return vm;
        }
    }
}
