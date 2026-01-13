namespace FrontGeyindirme.Models
{
    public class BlogImage : BaseEntity
    {
        public string ImageUrl { get; set; }
        public bool IsMain { get; set; } =false;
        public int BlogId { get; set; }
        public Blog Blog { get; set; }
    }
}
