using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.DTOs.Auth;

public sealed class RegisterRequest
{
    [Required, MaxLength(120)]
    public string FullName { get; init; } = string.Empty;

    [Required, EmailAddress, MaxLength(160)]
    public string Email { get; init; } = string.Empty;

    [Required, MinLength(8), MaxLength(100)]
    public string Password { get; init; } = string.Empty;
}
