using UserHobbies.Models;

namespace UserHobbies.Interfaces
{
    public interface IHobbyRepository
    {
        Task AddHobbyAsync(Hobby hobby);
        Task<Hobby?> GetHobbyByIdAsync(int id);
        Task DeleteHobbiesByUserIdAsync(int userId);
    }
}
