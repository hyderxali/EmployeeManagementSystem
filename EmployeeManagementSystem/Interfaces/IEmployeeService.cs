using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.ViewModels;

namespace EmployeeManagementSystem.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllEmployeesAsync(string? searchTerm);
        Task<EmployeeDTO?> GetByIdAsync(int id);
        Task AddEmployeeAsync(EmployeeDTO dto);
        Task UpdateEmployeeAsync(EmployeeDTO dto);
        Task DeleteEmployeeAsync(int id);
        Task<bool> ToggleStatusAsync(int id);
        Task<PaginatedList<Employee>> GetPagedEmployeesAsync(string? searchTerm, int pageIndex, int pageSize);
        bool IsEmailExists(string email);
        bool IsPhoneExists(string phoneNumber);

    }
}