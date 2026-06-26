namespace StoreApi.Models
{
    public class ProductMedia
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string? Thumbnail { get; set; }

        public string? ImageUrl { get; set; }

        public string? ReturnPolicy { get; set; }

        public int? MinimumOrderQuantity { get; set; }

        public string? Barcode { get; set; }

        public string? QrCode { get; set; }

        public Product? Product { get; set; }
    }
}