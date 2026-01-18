using System.Text.Json.Serialization;

public class LoginResponse
{
    [JsonPropertyName("idUSer")]
    public string IdUser { get; set; }

    public DateTime Expiration { get; set; }
    public string Username { get; set; }
    public List<string> Roles { get; set; }
    public string? StoreName { get; set; }
}
