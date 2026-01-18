using belanjayuk_fe.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using belanjayuk_fe.Models.Cart;


namespace belanjayuk_fe.Pages.Cart
{
    public class CartModel : PageModel
    {
        private readonly ApiService _api;
        public List<CartItemDto> Items { get; set; } = new();

        public CartModel(ApiService api) => _api = api;

        public async Task OnGetAsync()
        {
            var user = JsonSerializer.Deserialize<UserSession>(
                HttpContext.Session.GetString("USER")!);

            Items = (await _api.GetAsync<List<CartItemDto>>(
                $"/api/v1/cart/cart/{user!.IdUser}")
            ) ?? new();

        }

        public async Task<IActionResult> OnPostRemoveAsync(string idBuyerCart)
        {
            var user = JsonSerializer.Deserialize<UserSession>(
                HttpContext.Session.GetString("USER")!
            );

            await _api.DeleteAsync(
                $"/api/v1/cart/remove/{user!.IdUser}/{idBuyerCart}"
            );

            return RedirectToPage();
        }

        [BindProperty]
        public List<string> SelectedCartIds { get; set; } = new();

        public IActionResult OnPostCheckout()
        {
            if (SelectedCartIds == null || !SelectedCartIds.Any())
            {
                return RedirectToPage();
            }

            var ids = string.Join(",", SelectedCartIds);

            return RedirectToPage(
                "/Cart/Checkout",
                new { cartIds = ids }
            );
        }



    }

}
