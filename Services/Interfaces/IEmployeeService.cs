using EmployeeManagement.Api.DTOs.Employees;

namespace EmployeeManagement.Api.Services.Interfaces;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeResponse>> GetAllAsync();
    Task<EmployeeResponse> GetByIdAsync(int id);
    Task<EmployeeResponse> CreateAsync(EmployeeCreateRequest request);
    Task<EmployeeResponse> UpdateAsync(int id, EmployeeUpdateRequest request);
    Task DeleteAsync(int id);
}
