using FrontGeyindirme.Data;
using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.Blog;
using Microsoft.AspNetCore.Mvc;

namespace FrontGeyindirme.Controllers
{
    public class BlogController : Controller
    {
        private readonly IBlogService _blogService;

        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<BlogVM> blogs = await _blogService.GetAllAsync();
            return View(blogs);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return BadRequest();
            BlogDetailVM blog = await _blogService.GetById(id);
            if (blog is null) return NotFound();
            // Use explicit view path to avoid view lookup issues
            return View("~/Views/Blog/Details.cshtml", blog);
        }
    }
}
