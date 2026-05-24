using UserHobbies.Dtos;
using UserHobbies.Models;

namespace UserHobbies.Interfaces
{
    public interface IUserService
    {
        Task<ServiceResponse<string>> LoginAsync(string username, string password);
        Task<ServiceResponse<User>> CreateUserWithHobbiesAsync(User user, List<Hobby> hobbies);
        Task<ServiceResponse<User>> UpdateUserWithHobbiesAsync(User user, List<Hobby> hobbies);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task DeleteUserAsync(int id);

    }

    
}
