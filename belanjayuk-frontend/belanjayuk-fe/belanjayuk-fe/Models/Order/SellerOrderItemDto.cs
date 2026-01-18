namespace belanjayuk_fe.Models.Order
{
    public class SellerOrderItemDto
    {
        public string IdBuyerTransactionDetail { get; set; }
        public string IdProduct { get; set; }
        public string ProductName { get; set; }
        public int Qty { get; set; }
        public decimal PriceAtTransaction { get; set; }
        public string IdSeller { get; set; }
    }




}
