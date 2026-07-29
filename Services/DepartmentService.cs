using EmployeeManagement.Api.DTOs.Departments;
using EmployeeManagement.Api.Exceptions;
using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Repositories.Interfaces;
using EmployeeManagement.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Services;

public sealed class DepartmentService : IDepartmentService
{
    private readonly IRepository<Department> _departments;

    public DepartmentService(IRepository<Department> departments)
    {
        _departments = departments;
    }

    public async Task<IReadOnlyList<DepartmentResponse>> GetAllAsync()
    {
        var departments = await _departments.ListAsync(
            include: query => query.Include(department => department.Employees));

        return departments.Select(MapToResponse).ToList();
    }

    public async Task<DepartmentResponse> GetByIdAsync(int id)
    {
        var department = await _departments.FirstOrDefaultAsync(
            department => department.Id == id,
            query => query.Include(department => department.Employees));

        return department is null
            ? throw new NotFoundException("Department was not found.")
            : MapToResponse(department);
    }

    public async Task<DepartmentResponse> CreateAsync(DepartmentCreateRequest request)
    {
        var normalizedName = request.Name.Trim();
        if (await _departments.ExistsAsync(department => department.Name == normalizedName))
        {
            throw new ConflictException("A department with this name already exists.");
        }

        var department = new Department
        {
            Name = normalizedName,
            Description = request.Description?.Trim()
        };

        await _departments.AddAsync(department);
        await _departments.SaveChangesAsync();

        return MapToResponse(department);
    }

    public async Task<DepartmentResponse> UpdateAsync(int id, DepartmentUpdateRequest request)
    {
        var department = await _departments.FirstOrDefaultAsync(department => department.Id == id, asNoTracking: false)
            ?? throw new NotFoundException("Department was not found.");

        var normalizedName = request.Name.Trim();
        if (await _departments.ExistsAsync(existing => existing.Id != id && existing.Name == normalizedName))
        {
            throw new ConflictException("A department with this name already exists.");
        }

        department.Name = normalizedName;
        department.Description = request.Description?.Trim();

        await _departments.SaveChangesAsync();
        return MapToResponse(department);
    }

    public async Task DeleteAsync(int id)
    {
        var department = await _departments.FirstOrDefaultAsync(
            department => department.Id == id,
            query => query.Include(department => department.Employees),
            asNoTracking: false)
            ?? throw new NotFoundException("Department was not found.");

        if (department.Employees.Count > 0)
        {
            throw new ConflictException("Cannot delete a department that has employees.");
        }

        _departments.Delete(department);
        await _departments.SaveChangesAsync();
    }

    private static DepartmentResponse MapToResponse(Department department)
    {
        return new DepartmentResponse
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description,
            EmployeeCount = department.Employees.Count
        };
    }
}
