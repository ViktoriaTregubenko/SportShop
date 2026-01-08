namespace SportShop.Models
{
    public class Breadcrumb
    {
        public string? Text { get; set; }
        public string? Action { get; set; }
        public string? Controller { get; set; }
        public bool IsActive { get; set; }
    }
}