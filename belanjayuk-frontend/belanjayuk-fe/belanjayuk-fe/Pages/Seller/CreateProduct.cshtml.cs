using belanjayuk_fe.Models.Product;
using belanjayuk_fe.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using belanjayuk_fe.Models.Product;

namespace belanjayuk_fe.Pages.Seller
{
    public class CreateProductModel : PageModel
    {
        private readonly ApiService _api;

        public CreateProductModel(ApiService api)
        {
            _api = api;
        }

        [BindProperty]
        public CreateProductRequest Input { get; set; } = new();

        public List<CategoryDto> Categories { get; set; } = new();
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            Categories = await _api.GetAsync<List<CategoryDto>>("/api/v1/lookup/categories")
                         ?? new();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = JsonSerializer.Deserialize<UserSession>(
                HttpContext.Session.GetString("USER")!
            );

            if (user == null)
            {
                ErrorMessage = "Session habis. Silakan login ulang.";
                return RedirectToPage("/Auth/Login");
            }

            var (success, error, data) =
                await _api.PostAsync<CreateProductResponse>(
                    "/api/v1/products",
                    new
                    {
                        userId = user.IdUser, 
                        namaBarang = Input.NamaBarang,
                        deskripsiBarang = Input.DeskripsiBarang,
                        harga = Input.Harga,
                        diskon = Input.Diskon,
                        stok = Input.Stok,
                        idKategori = Input.IdKategori
                    });

            if (!success || data == null)
            {
                ErrorMessage = error ?? "Gagal menambah produk.";
                return Page();
            }

            var productId = data.IdProduct;

            await _api.PostAsync<object>(
                "/api/v1/products/image",
                new
                {
                    idProduct = productId,
                    productImage = Input.ImageUrl
                });

            return RedirectToPage("/Seller/Products");
        }

    }

}
