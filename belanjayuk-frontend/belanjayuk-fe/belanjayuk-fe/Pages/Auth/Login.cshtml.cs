using belanjayuk_fe.Models;
using belanjayuk_fe.Models.Auth;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

public class LoginModel : PageModel
{
    private readonly ApiService _api;

    public LoginModel(ApiService api)
    {
        _api = api;
    }

    [BindProperty]
    public LoginRequest Input { get; set; } = new();

    [BindProperty]
    public bool RememberMe { get; set; }

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        (bool success, string? error, LoginResponse? data)
            = await _api.PostAsync<LoginResponse>(
                "/api/v1/auth/login",
                new
                {
                    emailOrPhone = Input.EmailOrPhone,
                    password = Input.Password
                });

        if (!success || data == null)
        {
            ErrorMessage = error ?? "Email, nomor HP, atau kata sandi salah.";
            return Page();
        }

        var session = new UserSession
        {
            IdUser = data.IdUser,
            Username = data.Username,
            Roles = data.Roles,
            StoreName = data.StoreName
        };

        HttpContext.Session.SetString(
            "USER",
            JsonSerializer.Serialize(session)
        );

        if (RememberMe)
        {
            Response.Cookies.Append(
                "REMEMBER_ID",
                data.IdUser,   // ❗ BUKAN result.IdUser
                new CookieOptions
                {
                    Expires = DateTimeOffset.Now.AddDays(30),
                    HttpOnly = true,
                    Secure = true
                });
        }

        return RedirectToPage("/Index");
    }
}
