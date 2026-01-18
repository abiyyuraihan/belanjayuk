namespace belanjayuk_fe.Models.Seller
{
    public class RegisterSellerRequest
    {
        public string UserId { get; set; }
        public string NamaToko { get; set; }
        public string UrlToko { get; set; }
        public string Deskripsi { get; set; }
        public string AlamatLengkap { get; set; }
        public string? NoHpToko { get; set; }
    }
}
