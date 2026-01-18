namespace belanjayuk_fe.Models.Auth
{
    public class RegisterRequest
    {
        public string NamaLengkap { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string NoHP { get; set; }
        public string KataSandi { get; set; }
        public string KonfirmasiSandi { get; set; }
        public DateTime TanggalLahir { get; set; }
        public string IdGender { get; set; }
    }

}
