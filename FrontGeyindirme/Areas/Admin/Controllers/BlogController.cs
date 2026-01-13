using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels.Blog;
using Microsoft.AspNetCore.Mvc;

[Area("Admin")]
public class BlogController : Controller
{
    private readonly IBlogService _blogService;

    public BlogController(IBlogService blogService)
    {
        _blogService = blogService;
    }

    public async Task<IActionResult> Index()
    {
        var blogs = await _blogService.GetAllAsync();
        return View(blogs);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(BlogCreateVM model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _blogService.CreateAsync(model);
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _blogService.DeleteAsync(id);
        return RedirectToAction("Index");
    }

}
