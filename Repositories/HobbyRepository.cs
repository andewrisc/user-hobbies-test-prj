using Microsoft.EntityFrameworkCore;
using UserHobbies.Data;
using UserHobbies.Interfaces;
using UserHobbies.Models;

namespace UserHobbies.Repositories
{
    public class HobbyRepository : IHobbyRepository
    {
        private readonly AppDbContext _context;

        public HobbyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddHobbyAsync(Hobby hobby)
        {
            await _context.Hobbies.AddAsync(hobby);
        }

        public async Task<Hobby?> GetHobbyByIdAsync(int id)
        {
            return await _context.Hobbies.FindAsync(id);
        }

        public async Task DeleteHobbiesByUserIdAsync(int userId)
        {
            var hobbiesToDelete = await _context.Hobbies
                                                .Where(h => h.UserId == userId)
                                                .ToListAsync();

            if (hobbiesToDelete.Any())
            {
                _context.Hobbies.RemoveRange(hobbiesToDelete);
            }
        }
    }
}
