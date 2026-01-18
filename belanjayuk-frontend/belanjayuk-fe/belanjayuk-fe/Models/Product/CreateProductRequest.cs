namespace belanjayuk_fe.Models.Product
{
    public class CreateProductRequest
    {
        public string NamaBarang { get; set; }
        public string DeskripsiBarang { get; set; }
        public decimal Harga { get; set; }
        public decimal Diskon { get; set; }
        public int Stok { get; set; }
        public string IdKategori { get; set; }
        public string? ImageUrl { get; set; }
    }


}
