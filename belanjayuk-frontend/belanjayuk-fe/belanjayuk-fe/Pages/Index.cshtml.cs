using belanjayuk_fe.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

public class IndexModel : PageModel
{
    private readonly ApiService _api;

    public IndexModel(ApiService api)
    {
        _api = api;
    }

    public List<ProductSummaryDto> Products { get; set; } = new();

    public async Task OnGetAsync()
    {
        var result = await _api.GetAsync<List<ProductSummaryDto>>("/api/v1/products");
        if (result != null)
            Products = result;
    }

    public async Task<IActionResult> OnPostAddToCartAsync(string idProduct)
    {
        var user = JsonSerializer.Deserialize<UserSession>(
            HttpContext.Session.GetString("USER")!
        );

        var (success, error, _) = await _api.PostAsync<object>(
            "/api/v1/cart/add",
            new
            {
                userId = user!.IdUser,
                ProductId = idProduct,
                Quantity = 1
            }
        );


        if (!success)
        {
            TempData["Error"] = error ?? "Gagal menambahkan ke keranjang";
        }

        return RedirectToPage();
    }



}
