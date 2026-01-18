namespace belanjayuk_fe.Models.Order
{
    public class OrderDetailDto
    {
        public string ProductName { get; set; }
        public string IdSeller { get; set; }
        public int Qty { get; set; }
        public decimal PriceAtTransaction { get; set; }
    }

}
