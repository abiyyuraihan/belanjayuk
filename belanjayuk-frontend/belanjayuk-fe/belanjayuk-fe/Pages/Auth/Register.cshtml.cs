using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using belanjayuk_fe.Models.Auth;
using belanjayuk_fe.Models;

public class RegisterModel : PageModel
{
    private readonly ApiService _api;

    public RegisterModel(ApiService api)
    {
        _api = api;
    }

    [BindProperty]
    public RegisterRequest Input { get; set; } = new();

    public List<GenderDto> Genders { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        await LoadGenders();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadGenders();

        (bool success, string? error, object? data)
            = await _api.PostAsync<object>(
                "/api/v1/auth/register",
                new
                {
                    namaLengkap = Input.NamaLengkap,
                    username = Input.Username,
                    email = Input.Email,
                    noHP = Input.NoHP,
                    kataSandi = Input.KataSandi,
                    konfirmasiSandi = Input.KonfirmasiSandi,
                    tanggalLahir = Input.TanggalLahir,
                    idGender = Input.IdGender
                });

        if (!success)
        {
            ErrorMessage = error ?? "Gagal membuat akun. Periksa kembali data Anda.";
            return Page();
        }

        return RedirectToPage("/Auth/Login");
    }

    private async Task LoadGenders()
    {
        var genders = await _api.GetAsync<List<GenderDto>>(
            "/api/v1/lookup/genders");

        if (genders != null)
            Genders = genders;
    }
}
