namespace StoreApi.DTOs
{
    public class CartDto
    {
        public string? UserEmail { get; set; }

        public string? ProductTitle { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public string? ImageUrl { get; set; }
    }
}