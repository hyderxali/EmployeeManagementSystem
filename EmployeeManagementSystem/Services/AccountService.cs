using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Services
{
    public class AccountService : IAccountService
    {
        private readonly ApplicationDbContext _context;

        public AccountService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> ValidateUserAsync(string username, string password)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username.ToLower() == username.Trim().ToLower() && u.Password == password);
        }

        public async Task<bool> IsUsernameExistsAsync(string username)
        {
            return await _context.Users
                .AnyAsync(u => u.Username.ToLower() == username.Trim().ToLower());
        }

        public async Task RegisterUserAsync(RegisterDTO model)
        {
            var dbUser = new User
            {
                Username = model.Username.Trim(),
                Password = model.Password,
                Role = model.Role
            };

            _context.Users.Add(dbUser);
            await _context.SaveChangesAsync();
        }
    }
}