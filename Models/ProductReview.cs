namespace StoreApi.Models
{
    public class ProductReview
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int Rating { get; set; }

        public string? Comment { get; set; }

        public string? ReviewerName { get; set; }

        public string? ReviewerEmail { get; set; }

        public DateTime ReviewDate { get; set; }

        public Product? Product { get; set; }
    }
}