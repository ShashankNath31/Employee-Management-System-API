using EmployeeManagement.Api.DTOs.Auth;

namespace EmployeeManagement.Api.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task AssignRoleAsync(AssignRoleRequest request);
}
