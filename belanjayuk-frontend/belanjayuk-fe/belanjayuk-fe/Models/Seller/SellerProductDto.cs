namespace belanjayuk_fe.Models.Seller
{
    public class SellerProductDto
    {
        public string IdProduct { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountProduct { get; set; }
        public decimal PriceAfterDiscount { get; set; }
        public int Qty { get; set; }
    }
}
