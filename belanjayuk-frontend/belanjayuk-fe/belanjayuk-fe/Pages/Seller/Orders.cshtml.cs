using System.Text.Json;
using belanjayuk_fe.Models.Order;
using belanjayuk_fe.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace belanjayuk_fe.Pages.Seller
{
    public class OrdersModel : PageModel
    {
        private readonly ApiService _api;

        public List<OrderHeaderDto> Orders { get; set; } = new();

        public OrdersModel(ApiService api)
        {
            _api = api;
        }

        public async Task OnGetAsync()
        {
            var userJson = HttpContext.Session.GetString("USER");
            if (userJson == null) return;

            var user = JsonSerializer.Deserialize<UserSession>(userJson);

            var allOrders = await _api.GetAsync<List<OrderHeaderDto>>(
                $"/api/v1/orders/cart/{user!.IdUser}"
            ) ?? new();

            Orders = allOrders
                .Where(o => o.Products.Any())
                .ToList();
        }
    }
}
