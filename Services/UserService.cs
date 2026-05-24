using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserHobbies.Dtos;
using UserHobbies.Interfaces;
using UserHobbies.Models;
using UserHobbies.Repositories;

namespace UserHobbies.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IHobbyRepository _hobbyRepository;
        private readonly IConfiguration _configuration; 

        public UserService(IUserRepository userRepository, IConfiguration configuration, IHobbyRepository hobbyRepository)
        {
            _userRepository = userRepository;
            _hobbyRepository = hobbyRepository;
            _configuration = configuration;
        }


        public async Task<IEnumerable<User>> GetAllUsersAsync() 
            => await _userRepository.GetAllUsersAsync();

        public async Task<ServiceResponse<string>> LoginAsync(string username, string password)
        {
            var user = await _userRepository.GetUserByFullnameAsync(username);
            if (user == null)
            {
                return new ServiceResponse<string> { Success = false, Message = "Username or password wrong." };
            }

            var isPasswordValid = (password + "_hashed") == user.PasswordHash; //anggap ada hashed nya 

            if (!isPasswordValid)
            {
                return new ServiceResponse<string> { Success = false, Message = "Username or password wrong." };
            }

            var token = GenerateJwtToken(user);

            return new ServiceResponse<string> { Success = true, Data = token };
        }

        private string GenerateJwtToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, user.FullName!),
            new Claim("userId", user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(8), 
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<ServiceResponse<User>> CreateUserWithHobbiesAsync(User user, List<Hobby> hobbies)
        {
            var existingUser = await _userRepository.GetUserByFullnameAsync(user.FullName); 
            if (existingUser != null)
            {
                return new ServiceResponse<User> { Success = false, Message = "Username sudah ada." };
            }

            user.PasswordHash = user.PasswordHash + "_hashed"; //anggap ada hashed nya 

            user.Hobbies = hobbies;

            await _userRepository.AddUserAsync(user);

            return new ServiceResponse<User> { Success = true, Data = user };
        }

        public async Task<ServiceResponse<User>> UpdateUserWithHobbiesAsync(User user, List<Hobby> hobbies)
        {
            var existingUser = await _userRepository.GetUserByIdAsync(user.Id);
            if (existingUser == null)
            {
                return new ServiceResponse<User> { Success = false, Message = "User Not Found." };
            }

            existingUser.FullName = user.FullName;
            existingUser.Email = user.Email;

            await _hobbyRepository.DeleteHobbiesByUserIdAsync(user.Id);
            foreach (var newHobby in hobbies)
            {
                newHobby.UserId = existingUser.Id;
                existingUser.Hobbies.Add(newHobby);
            }

            await _userRepository.UpdateUserAsync(existingUser);

            return new ServiceResponse<User> { Success = true, Data = existingUser };
        }

        public async Task<User?> GetUserByIdAsync(int id) => await _userRepository.GetUserByIdAsync(id);

        public async Task DeleteUserAsync(int id) => await _userRepository.DeleteUserAsync(id);

    }
}
