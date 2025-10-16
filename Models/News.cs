namespace DemoApi.Models
{
    public class News
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int MenuId { get; set; }
        public Menu? Menu { get; set; }
    }
}
