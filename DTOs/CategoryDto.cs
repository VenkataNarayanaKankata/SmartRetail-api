namespace StoreApi.DTOs
{
    public class CategoryDto
    {
        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public string? ImageUrl { get; set; }

        public int DisplayOrder { get; set; }
    }
}