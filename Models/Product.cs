using StoreApi.Models;

namespace StoreApi.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public string? Category { get; set; }

        public decimal? Price { get; set; }

        public decimal? DiscountPercentage { get; set; }

        public decimal? Rating { get; set; }

        public int? Stock { get; set; }

        public string? Brand { get; set; }

        public string? Sku { get; set; }

        public int? Weight { get; set; }

        public string? WarrantyInformation { get; set; }

        public string? ShippingInformation { get; set; }

        public string? AvailabilityStatus { get; set; }

        public List<ProductReview>? Reviews { get; set; }

        public ProductMedia? Media { get; set; }
    }
}