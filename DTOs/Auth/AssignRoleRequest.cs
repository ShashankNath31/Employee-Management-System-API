using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.DTOs.Auth;

public sealed class AssignRoleRequest
{
    [Required]
    public string UserId { get; init; } = string.Empty;

    [Required]
    public string Role { get; init; } = string.Empty;
}
