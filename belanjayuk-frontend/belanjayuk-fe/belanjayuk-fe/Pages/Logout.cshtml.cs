using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace belanjayuk_fe.Pages
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnPost()
        {
            HttpContext.Session.Clear();

            Response.Cookies.Delete("REMEMBER_ID");

            return RedirectToPage("/Auth/Login");
        }
    }
}
