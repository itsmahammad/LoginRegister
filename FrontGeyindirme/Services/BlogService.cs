using FrontGeyindirme.Data;
using FrontGeyindirme.Models;
using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.Blog;
using Microsoft.EntityFrameworkCore;

namespace FrontGeyindirme.Services
{
    public class BlogService : IBlogService
    {
        private readonly AppDbContext _context;
        private readonly IFileService _fileService;
        public BlogService(AppDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task CreateAsync(BlogCreateVM model)
        {
            var blog = new Blog
            {
                Title = model.Title,
                Description = model.Description,
                CreatedAt = DateTime.UtcNow
            };

            _context.Blogs.Add(blog);
            await _context.SaveChangesAsync();

            var mainFileName = _fileService.GenerateUniqueFileName(model.MainImage.FileName);
            var mainPath = _fileService.GeneratePathForFile("assets/img/", mainFileName);
            await _fileService.UploadAsync(model.MainImage, mainPath);

            _context.BlogImages.Add(new BlogImage
            {
                BlogId = blog.Id,
                ImageUrl = mainFileName,
                IsMain = true
            });

            if (model.GalleryImages != null)
            {
                foreach (var image in model.GalleryImages)
                {
                    var fileName = _fileService.GenerateUniqueFileName(image.FileName);
                    var path = _fileService.GeneratePathForFile("assets/img/", fileName);
                    await _fileService.UploadAsync(image, path);

                    _context.BlogImages.Add(new BlogImage
                    {
                        BlogId = blog.Id,
                        ImageUrl = fileName,
                        IsMain = false
                    });
                }
            }

            await _context.SaveChangesAsync();
        }



        public async Task<IEnumerable<BlogVM>> GetAllAsync(int? take = null)
        {
            IEnumerable<BlogVM> blogs = await _context.Blogs.Include(m => m.BlogImages).Select(m => new BlogVM
            {
                Id = m.Id,
                CreatedAt = m.CreatedAt,
                Title = m.Title,
                Description = m.Description,
                ImageUrl = m.BlogImages!.FirstOrDefault() != null ? m.BlogImages!.FirstOrDefault()!.ImageUrl : String.Empty
            }).ToListAsync();
            return take is not null ? blogs.Take(take.Value) : blogs;
        }

        public async Task<BlogDetailVM?> GetById(int? id)
        {
            if (id is null) return null;

            BlogDetailVM blog = await _context.Blogs.Include(m => m.BlogImages).Select(m => new BlogDetailVM
            {
                Id = m.Id,
                Title = m.Title,
                Description = m.Description,
                CreatedAt = m.CreatedAt,
                BlogImages = m.BlogImages!.Select(b => new BlogImageDetailVM
                {
                    ImageUrl = b.ImageUrl,
                    IsMain = b.IsMain
                })
            }).FirstOrDefaultAsync(m => m.Id == id.Value);

            return blog;
        }

        public async Task DeleteAsync(int id)
        {
            var blog = await _context.Blogs
                .Include(b => b.BlogImages)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (blog == null)
                throw new KeyNotFoundException("Blog not found");
            foreach (var image in blog.BlogImages)
            {
                var path = _fileService.GeneratePathForFile("blog", image.ImageUrl);
                _fileService.Delete(path);
            }
            _context.Blogs.Remove(blog);
            await _context.SaveChangesAsync();
        }
    }
}