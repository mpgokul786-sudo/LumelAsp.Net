namespace WebApplication1.Models
{
    public class Order
    {
        public string OrderID { get; set; } = string.Empty;
        public string ProductID { get; set; } = string.Empty;
        public string CustomerID { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public DateTime DateOfSale { get; set; }
        public int QuantitySold { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal ShippingCost { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
    }
}
