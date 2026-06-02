using EmployeeManagement.Api.DTOs.Departments;

namespace EmployeeManagement.Api.Services.Interfaces;

public interface IDepartmentService
{
    Task<IReadOnlyList<DepartmentResponse>> GetAllAsync();
    Task<DepartmentResponse> GetByIdAsync(int id);
    Task<DepartmentResponse> CreateAsync(DepartmentCreateRequest request);
    Task<DepartmentResponse> UpdateAsync(int id, DepartmentUpdateRequest request);
    Task DeleteAsync(int id);
}
