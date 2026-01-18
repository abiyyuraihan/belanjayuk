using belanjayuk_fe.Models;
using belanjayuk_fe.Models.Order;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace belanjayuk_fe.Pages.Orders
{
    public class IndexModel : PageModel
    {
        private readonly ApiService _api;
        public List<OrderHeaderDto> Orders { get; set; } = new();

        public IndexModel(ApiService api)
        {
            _api = api;
        }

        public async Task OnGetAsync()
        {
            var userJson = HttpContext.Session.GetString("USER");
            if (userJson == null) return;

            var user = JsonSerializer.Deserialize<UserSession>(userJson);

            Orders = await _api.GetAsync<List<OrderHeaderDto>>(
                $"/api/v1/orders/cart/{user!.IdUser}"
            ) ?? new();
        }
    }
}
