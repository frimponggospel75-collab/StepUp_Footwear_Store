namespace StepUp.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string Size { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

        // Calculated property — no need to store this in the database
        public decimal Subtotal => UnitPrice * Quantity;
    }
}