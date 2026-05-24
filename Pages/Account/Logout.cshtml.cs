using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace UserHobbies.Pages.Account
{
    public class LogoutModel : PageModel
    {
    
        public IActionResult OnGet()
        {
            return RedirectToPage("/Index");
        }
        public async Task<IActionResult> OnPostAsync()
        {
            Response.Cookies.Delete("jwt_token");
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToPage("/Account/Login");
        }
    }

}
