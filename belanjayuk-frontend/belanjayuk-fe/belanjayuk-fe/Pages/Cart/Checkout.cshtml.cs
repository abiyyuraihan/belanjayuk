using belanjayuk_fe.Models;
using belanjayuk_fe.Models.Payment;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;

namespace belanjayuk_fe.Pages.Cart
{
    public class CheckoutModel : PageModel
    {
        private readonly ApiService _api;

        public CheckoutModel(ApiService api)
        {
            _api = api;
        }

        [BindProperty]
        public string SelectedPaymentId { get; set; } = "";

        public List<SelectListItem> PaymentOptions { get; set; } = new();

        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            var payments = await _api.GetAsync<List<PaymentDto>>(
                "/api/v1/cart/payment-options"
            );

            if (payments != null)
            {
                PaymentOptions = payments.Select(p => new SelectListItem
                {
                    Value = p.IdPayment,
                    Text = p.PaymentName
                }).ToList();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userJson = HttpContext.Session.GetString("USER");
            if (userJson == null)
                return RedirectToPage("/Auth/Login");

            var user = JsonSerializer.Deserialize<UserSession>(userJson);

            if (string.IsNullOrEmpty(SelectedPaymentId))
            {
                ErrorMessage = "Metode pembayaran wajib dipilih.";
                await OnGetAsync();
                return Page();
            }

            var response = await _api.PostAsync<object>(
                "/api/v1/cart/checkout",
                new
                {
                    userId = user!.IdUser,
                    idPayment = SelectedPaymentId
                }
            );

            if (!response.success)
            {
                ErrorMessage = response.errorMessage;
                await OnGetAsync();
                return Page();
            }

            return RedirectToPage("/Orders/Index");
        }
    }
}
