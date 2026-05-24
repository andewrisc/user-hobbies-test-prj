using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using UserHobbies.Interfaces;
using UserHobbies.Models;

namespace UserHobbies.Pages.Users
{
    [Authorize]
    public class UpsertModel : PageModel
    {
        private readonly IUserService _userService;

        [BindProperty]
        public InputModel Input { get; set; }
        public bool IsCreateMode { get; set; }

        #region InputModel
        public class InputModel
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Full name must be filled")]
            [Display(Name = "Full Name")]
            public string Fullname { get; set; }

            [Required, EmailAddress]
            public string Email { get; set; }

            [Required]
            public string? Password { get; set; }
            public List<HobbyInputModel> Hobbies { get; set; } = new();
        }

        public class HobbyInputModel
        {
            public int Id { get; set; } 
            [Required]
            public string Name { get; set; }
            public string? Description { get; set; }
        }
        #endregion

        public UpsertModel(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                IsCreateMode = true;
                Input = new InputModel(); 
            }
            else
            {
                IsCreateMode = false;
                var user = await _userService.GetUserByIdAsync(id.Value);
                if (user == null)
                {
                    return NotFound(); 
                }
                Input = new InputModel
                {
                    Id = user.Id,
                    Fullname = user.FullName,
                    Email = user.Email,
                    Hobbies = user.Hobbies.Select(h => new HobbyInputModel
                    {
                        Id = h.Id,
                        Name = h.Name
                    }).ToList()
                };
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Input.Id != 0)
            {
                ModelState.Remove("Input.Password");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = new User
            {
                Id = Input.Id,
                FullName = Input.Fullname,
                Email = Input.Email,
                PasswordHash = Input.Password 
            };

            var hobbies = Input.Hobbies.Select(h => new Hobby
            {
                Id = h.Id,
                Name = h.Name
            }).ToList();

            if (Input.Id == 0)
            {
                await _userService.CreateUserWithHobbiesAsync(user, hobbies);
            }
            else
            {
                await _userService.UpdateUserWithHobbiesAsync(user, hobbies);
            }

            
            return RedirectToPage("./Index");
        }
    }
}
