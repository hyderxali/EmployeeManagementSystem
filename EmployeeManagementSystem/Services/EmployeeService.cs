using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Interfaces;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;

        public EmployeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync(string? searchTerm)
        {
            var query = _context.Employees.AsQueryable();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(e => e.FullName.Contains(searchTerm) || e.Department.Contains(searchTerm));
            }
            return await query.ToListAsync();
        }

        public async Task<EmployeeDTO?> GetByIdAsync(int id)
        {
            var e = await _context.Employees.FindAsync(id);
            if (e == null) return null;

            return new EmployeeDTO
            {
                Id = e.Id,
                FullName = e.FullName,
                Email = e.Email,
                PhoneNumber = e.PhoneNumber,
                Department = e.Department,
                Designation = e.Designation,
                JoiningDate = e.JoiningDate.Date,
                Salary = e.Salary,
                IsActive = e.IsActive
            };
        }

        public async Task AddEmployeeAsync(EmployeeDTO dto)
        {
            var emp = new Employee
            {
                FullName = dto.FullName.Trim(),
                Email = dto.Email.Trim().ToLower(),
                PhoneNumber = dto.PhoneNumber.Trim(),
                Department = dto.Department,
                Designation = dto.Designation,
                JoiningDate = dto.JoiningDate.Date,
                Salary = dto.Salary,
                IsActive = dto.IsActive
            };
            await _context.Employees.AddAsync(emp);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEmployeeAsync(EmployeeDTO dto)
        {
            var emp = await _context.Employees.FindAsync(dto.Id);
            if (emp != null)
            {
                emp.FullName = dto.FullName.Trim();
                emp.Email = dto.Email.Trim().ToLower();
                emp.PhoneNumber = dto.PhoneNumber.Trim();
                emp.Department = dto.Department;
                emp.Designation = dto.Designation;
                emp.JoiningDate = dto.JoiningDate.Date;
                emp.Salary = dto.Salary;
                emp.IsActive = dto.IsActive;

                _context.Employees.Update(emp);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            if (emp != null)
            {
                _context.Employees.Remove(emp);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ToggleStatusAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return false;

            employee.IsActive = !employee.IsActive;

            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PaginatedList<Employee>> GetPagedEmployeesAsync(string? searchTerm, int pageIndex, int pageSize)
        {
            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(e => e.FullName.Contains(searchTerm) || e.Department.Contains(searchTerm));
            }

            int totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(e => e.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedList<Employee>(items, totalCount, pageIndex, pageSize);
        }

        public bool IsEmailExists(string email)
        {
            return _context.Employees.Any(e => e.Email.Trim() == email.Trim());
        }
        public bool IsPhoneExists(string phoneNumber)
        {
            return _context.Employees.Any(e => e.PhoneNumber.Trim() == phoneNumber.Trim());
        }
    }
}