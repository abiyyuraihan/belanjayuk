using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using belanjayuk_fe.Models;
using belanjayuk_fe.Models.Seller;

namespace belanjayuk_fe.Pages.Seller
{
    public class RegisterModel : PageModel
    {
        private readonly ApiService _api;

        public RegisterModel(ApiService api)
        {
            _api = api;
        }

        [BindProperty]
        public RegisterSellerRequest Input { get; set; }

        public string ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            var userJson = HttpContext.Session.GetString("USER");
            if (userJson == null)
                return RedirectToPage("/Auth/Login");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userJson = HttpContext.Session.GetString("USER");
            if (userJson == null)
                return RedirectToPage("/Auth/Login");

            var user = JsonSerializer.Deserialize<UserSession>(userJson);
            Input.UserId = user.IdUser;
            var (success, error, _) = await _api.PostAsync<object>(
                "/api/v1/seller/register",
                new
                {
                    userId = Input.UserId,
                    NamaToko = Input.NamaToko,
                    UrlToko = Input.UrlToko,
                    Deskripsi = Input.Deskripsi,
                    AlamatLengkap = Input.AlamatLengkap,
                    NoHpToko = Input.NoHpToko
                });

            if (!success)
            {
                ErrorMessage = error ?? "Gagal mendaftarkan seller.";
                return Page();
            }

            HttpContext.Session.Clear();
            Response.Cookies.Delete("REMEMBER_ID");

            return RedirectToPage("/Auth/Login");
        }
    }
}

