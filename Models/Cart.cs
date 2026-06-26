using System.ComponentModel.DataAnnotations;

namespace StoreApi.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }

        public string? UserEmail { get; set; }

        public string? ProductTitle { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public decimal TotalPrice { get; set; }

        public string? ImageUrl { get; set; }
    }
}