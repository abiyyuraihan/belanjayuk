namespace belanjayuk_fe.Models
{
    public class UserSession
    {
        public string IdUser { get; set; }
        public string Username { get; set; }
        public List<string> Roles { get; set; } = new();

        public string? StoreName { get; set; }
    }
}
