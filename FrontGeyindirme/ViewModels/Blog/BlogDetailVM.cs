namespace FrontGeyindirme.ViewModels.Blog
{
    public class BlogDetailVM
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public IEnumerable<BlogImageDetailVM>? BlogImages { get; set; } = null;
    }
}
