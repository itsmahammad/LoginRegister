using FrontGeyindirme.Models;
using FrontGeyindirme.ViewModels.Blog;
using FrontGeyindirme.ViewModels.Expert;
using FrontGeyindirme.ViewModels.Slider;
using FrontGeyindirme.ViewModels.SliderInfo;

namespace FrontGeyindirme.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<SliderUIVM> Sliders { get; set; }
        public SliderInfoVM SliderInfo { get; set; }
        public IEnumerable<BlogVM> Blogs { get; set; }
        public List<ExpertVM> Experts { get; set; }
    }
}
