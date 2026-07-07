namespace StoreApi.Models
{
    public class SubCategory
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // Parent Category
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        public string? ImageUrl { get; set; }

        public int DisplayOrder { get; set; } = 1;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    

        public List<Product>? Products { get; set; }
    }
}