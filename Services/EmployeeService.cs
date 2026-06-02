using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.DTOs.Employees;
using EmployeeManagement.Api.Exceptions;
using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Repositories.Interfaces;
using EmployeeManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Services;

public sealed class EmployeeService : IEmployeeService
{
    private readonly IRepository<Employee> _employees;
    private readonly IRepository<Department> _departments;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public EmployeeService(
        IRepository<Employee> employees,
        IRepository<Department> departments,
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context)
    {
        _employees = employees;
        _departments = departments;
        _userManager = userManager;
        _context = context;
    }

    public async Task<IReadOnlyList<EmployeeResponse>> GetAllAsync()
    {
        var employees = await _employees.ListAsync(
            include: query => query.Include(employee => employee.Department));

        return employees.Select(MapToResponse).ToList();
    }

    public async Task<EmployeeResponse> GetByIdAsync(int id)
    {
        var employee = await _employees.FirstOrDefaultAsync(
            employee => employee.Id == id,
            query => query.Include(employee => employee.Department));

        return employee is null
            ? throw new NotFoundException("Employee was not found.")
            : MapToResponse(employee);
    }

    public async Task<EmployeeResponse> CreateAsync(EmployeeCreateRequest request)
    {
        await ValidateDepartmentAsync(request.DepartmentId);
        await ValidateUserAsync(request.UserId);

        if (await _employees.ExistsAsync(employee => employee.Email == request.Email))
        {
            throw new ConflictException("An employee with this email already exists.");
        }

        if (!string.IsNullOrWhiteSpace(request.UserId)
            && await _employees.ExistsAsync(employee => employee.UserId == request.UserId))
        {
            throw new ConflictException("This user is already linked to an employee.");
        }

        var employee = new Employee
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            JobTitle = request.JobTitle.Trim(),
            HireDate = request.HireDate,
            Salary = request.Salary,
            DepartmentId = request.DepartmentId,
            UserId = string.IsNullOrWhiteSpace(request.UserId) ? null : request.UserId
        };

        await _employees.AddAsync(employee);
        await _context.SaveChangesAsync();

        var created = await _employees.FirstOrDefaultAsync(
            current => current.Id == employee.Id,
            query => query.Include(current => current.Department))
            ?? employee;

        return MapToResponse(created);
    }

    public async Task<EmployeeResponse> UpdateAsync(int id, EmployeeUpdateRequest request)
    {
        var employee = await _employees.FirstOrDefaultAsync(
            employee => employee.Id == id,
            query => query.Include(employee => employee.Department),
            asNoTracking: false)
            ?? throw new NotFoundException("Employee was not found.");

        await ValidateDepartmentAsync(request.DepartmentId);
        await ValidateUserAsync(request.UserId);

        if (await _employees.ExistsAsync(existing => existing.Id != id && existing.Email == request.Email))
        {
            throw new ConflictException("An employee with this email already exists.");
        }

        if (!string.IsNullOrWhiteSpace(request.UserId)
            && await _employees.ExistsAsync(existing => existing.Id != id && existing.UserId == request.UserId))
        {
            throw new ConflictException("This user is already linked to another employee.");
        }

        employee.FirstName = request.FirstName.Trim();
        employee.LastName = request.LastName.Trim();
        employee.Email = request.Email.Trim();
        employee.PhoneNumber = request.PhoneNumber?.Trim();
        employee.JobTitle = request.JobTitle.Trim();
        employee.HireDate = request.HireDate;
        employee.Salary = request.Salary;
        employee.DepartmentId = request.DepartmentId;
        employee.UserId = string.IsNullOrWhiteSpace(request.UserId) ? null : request.UserId;

        await _context.SaveChangesAsync();

        var updated = await _employees.FirstOrDefaultAsync(
            current => current.Id == employee.Id,
            query => query.Include(current => current.Department))
            ?? employee;

        return MapToResponse(updated);
    }

    public async Task DeleteAsync(int id)
    {
        var employee = await _employees.FirstOrDefaultAsync(employee => employee.Id == id, asNoTracking: false)
            ?? throw new NotFoundException("Employee was not found.");

        _employees.Delete(employee);
        await _context.SaveChangesAsync();
    }

    private async Task ValidateDepartmentAsync(int departmentId)
    {
        if (!await _departments.ExistsAsync(department => department.Id == departmentId))
        {
            throw new BadRequestException("Department does not exist.");
        }
    }

    private async Task ValidateUserAsync(string? userId)
    {
        if (!string.IsNullOrWhiteSpace(userId) && await _userManager.FindByIdAsync(userId) is null)
        {
            throw new BadRequestException("User does not exist.");
        }
    }

    private static EmployeeResponse MapToResponse(Employee employee)
    {
        return new EmployeeResponse
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            PhoneNumber = employee.PhoneNumber,
            JobTitle = employee.JobTitle,
            HireDate = employee.HireDate,
            Salary = employee.Salary,
            DepartmentId = employee.DepartmentId,
            DepartmentName = employee.Department?.Name ?? string.Empty,
            UserId = employee.UserId
        };
    }
}
