using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using belanjayuk_fe.Models;
using belanjayuk_fe.Models.Seller;
using Microsoft.AspNetCore.Mvc;

namespace belanjayuk_fe.Pages.Seller
{
    public class ProductsModel : PageModel
    {
        private readonly ApiService _api;

        public ProductsModel(ApiService api)
        {
            _api = api;
        }

        public List<SellerProductDto> Products { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var json = HttpContext.Session.GetString("USER");
            if (json == null)
                return RedirectToPage("/Auth/Login");

            var user = JsonSerializer.Deserialize<UserSession>(json);

            if (!user.Roles.Contains("seller"))
                return RedirectToPage("/Index");

            var result = await _api.GetAsync<List<SellerProductDto>>(
                $"/api/v1/seller/my-products/{user.IdUser}");

            if (result != null)
                Products = result;

            return Page();
        }
    }
}
