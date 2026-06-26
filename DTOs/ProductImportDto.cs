namespace StoreApi.DTOs
{
    public class ProductImportDto
    {
        public List<ProductData>? Products { get; set; }
    }

    public class ProductData
    {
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

        public List<ReviewData>? Reviews { get; set; }

        public List<string>? Images { get; set; }

        public string? Thumbnail { get; set; }

        public string? ReturnPolicy { get; set; }

        public int? MinimumOrderQuantity { get; set; }

        public MetaData? Meta { get; set; }
    }

    public class ReviewData
    {
        public int Rating { get; set; }

        public string? Comment { get; set; }

        public string? ReviewerName { get; set; }

        public string? ReviewerEmail { get; set; }
    }

    public class MetaData
    {
        public string? Barcode { get; set; }

        public string? QrCode { get; set; }
    }
}