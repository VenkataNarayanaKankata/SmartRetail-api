namespace StoreApi.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string? ImageUrl { get; set; }

        public int DisplayOrder { get; set; } = 1;

        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<Product>? Products { get; set; }
        public List<SubCategory>? SubCategories { get; set; }
    }
}