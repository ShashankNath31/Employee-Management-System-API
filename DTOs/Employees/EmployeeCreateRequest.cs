using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.DTOs.Employees;

public sealed class EmployeeCreateRequest
{
    [Required, MaxLength(80)]
    public string FirstName { get; init; } = string.Empty;

    [Required, MaxLength(80)]
    public string LastName { get; init; } = string.Empty;

    [Required, EmailAddress, MaxLength(160)]
    public string Email { get; init; } = string.Empty;

    [MaxLength(30)]
    public string? PhoneNumber { get; init; }

    [Required, MaxLength(100)]
    public string JobTitle { get; init; } = string.Empty;

    public DateOnly HireDate { get; init; } = DateOnly.FromDateTime(DateTime.UtcNow);

    [Range(0, 999999999)]
    public decimal Salary { get; init; }

    [Range(1, int.MaxValue)]
    public int DepartmentId { get; init; }

    public string? UserId { get; init; }
}
