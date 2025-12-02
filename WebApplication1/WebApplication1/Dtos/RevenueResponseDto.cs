namespace WebApplication1.Dtos
{
    public class RevenueResponseDto
    {
        public decimal TotalReveue { get; set; }

    }

    public class Product { 
    
        public string catagory { get; set; }
        public decimal revenue { get; set; }
    }

    public class Catagory
    { 
        public string productName { get; set; }
        public decimal revenue { get; set; }
        public string? productID { get; set; }
    }
}
