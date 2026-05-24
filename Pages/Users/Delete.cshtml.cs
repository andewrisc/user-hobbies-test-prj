using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UserHobbies.Interfaces;
using UserHobbies.Models;

namespace UserHobbies.Pages.Users
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly IUserService _userService;

        [BindProperty]
        public User UserToDelete { get; set; }

        public DeleteModel(IUserService userService)
        {
            _userService = userService;
        }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            UserToDelete = await _userService.GetUserByIdAsync(id);

            if (UserToDelete == null)
            {
                return NotFound();
            }
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            await _userService.DeleteUserAsync(UserToDelete.Id);

            return RedirectToPage("./Index");
        }
    }
}
