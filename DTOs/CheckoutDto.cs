namespace StoreApi.DTOs
{
    public class CheckoutDto
    {
        public string? UserEmail { get; set; }

        public string? PaymentMethod { get; set; }

        public string? ShippingAddress { get; set; }
    }
}