namespace StoreApi.DTOs
{
    public class SubCategoryDto
    {
        public string Name { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public string? ImageUrl { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;
    }
}