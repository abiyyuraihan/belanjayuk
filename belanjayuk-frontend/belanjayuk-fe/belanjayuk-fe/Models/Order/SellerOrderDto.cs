using belanjayuk_fe.Models.Order;

public class SellerOrderDto
{
    public string IdBuyerTransaction { get; set; }
    public DateTime TransactionDate { get; set; }
    public decimal FinalPrice { get; set; }
    public string PaymentName { get; set; }
    public List<SellerOrderItemDto> Products { get; set; } = new();
}
