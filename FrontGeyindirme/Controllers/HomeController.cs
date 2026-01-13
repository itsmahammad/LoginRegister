using System.Collections.Generic;
using System.Diagnostics;
using FrontGeyindirme.Data;
using FrontGeyindirme.Models;
using FrontGeyindirme.Services.Interfaces;
using FrontGeyindirme.ViewModels;
using FrontGeyindirme.ViewModels.Blog;
using FrontGeyindirme.ViewModels.Slider;
using FrontGeyindirme.ViewModels.SliderInfo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FrontGeyindirme.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISliderService _sliderService;
        private readonly IBlogService _blogService;
        private readonly ISliderInfoService _sliderInfoService;
        private readonly IExpertService _expertService;

        public HomeController(ISliderService sliderService,
                              IBlogService blogService,
                              ISliderInfoService sliderInfoService,
                              IExpertService expertService)
        {
            _sliderService = sliderService;
            _blogService = blogService;
            _sliderInfoService = sliderInfoService;
            _expertService = expertService;
        }
        public async Task<IActionResult> Index()
        {

            IEnumerable<SliderUIVM> sliders = await _sliderService.GetAllAsync();
            SliderInfoVM sliderInfo = await _sliderInfoService.GetAllAsync();
            IEnumerable<BlogVM> blogs = await _blogService.GetAllAsync();
            HomeVM viewModel = new HomeVM()
            {
                Sliders = sliders,
                SliderInfo = sliderInfo,
                Blogs = blogs.Take(3),
                Experts = await _expertService.GetAllAsync()
            };
            return View(viewModel);
        }

      
    }
}
