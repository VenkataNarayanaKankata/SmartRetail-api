namespace StoreApi.DTOs
{
    public class ProductDto
    {
        // Product Table
        public string? Title { get; set; }

        public string? Description { get; set; }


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

        // ProductMedia Table
        public string? ImageUrl { get; set; }

        public string? Thumbnail { get; set; }

        public string? ReturnPolicy { get; set; }

        public int? MinimumOrderQuantity { get; set; }

        public string? Barcode { get; set; }

        public string? QrCode { get; set; }
        public int CategoryId { get; set; }

        public int SubCategoryId { get; set; }
    }
}