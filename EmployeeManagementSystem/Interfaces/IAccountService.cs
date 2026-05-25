using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.ViewModels;

namespace EmployeeManagementSystem.Interfaces
{
    public interface IAccountService
    {
        Task<User?> ValidateUserAsync(string username, string password);
        Task<bool> IsUsernameExistsAsync(string username);
        Task RegisterUserAsync(RegisterDTO model);
    }
}