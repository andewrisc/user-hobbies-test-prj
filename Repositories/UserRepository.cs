using Microsoft.EntityFrameworkCore;
using UserHobbies.Data;
using UserHobbies.Interfaces;
using UserHobbies.Models;

namespace UserHobbies.Repositories
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<User?> GetUserByFullnameAsync(string fullname) 
            => await _context.Users.FirstOrDefaultAsync(u => u.FullName == fullname);

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Users
                          .Include(u => u.Hobbies)
                          .ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users
                                 .Include(u => u.Hobbies)
                                 .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user != null)
            {
                _context.Users.Remove(user);

                await _context.SaveChangesAsync();
            }
        }
    }
}
