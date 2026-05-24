using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UserHobbies.Interfaces;
using UserHobbies.Models;


namespace UserHobbies.Pages.Users
{

    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IUserService _userService;

        public List<User> UserList { get; set; }

        public IndexModel(IUserService userService)
        {
            _userService = userService;
        }

        public async Task OnGetAsync()
        {
            UserList = (await _userService.GetAllUsersAsync()).ToList();
        }
    }
}
