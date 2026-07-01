using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StepUp.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        // Which order does this item belong to?
        public int OrderId { get; set; }
        public Order? Order { get; set; }

        // Which product is this item?
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        // We snapshot the name and price at time of purchase
        // (in case the product price changes later)
        public string ProductName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        public string Size { get; set; } = string.Empty;
    }
}