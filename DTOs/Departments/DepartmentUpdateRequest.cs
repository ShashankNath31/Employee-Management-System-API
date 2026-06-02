using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.DTOs.Departments;

public sealed class DepartmentUpdateRequest
{
    [Required, MaxLength(120)]
    public string Name { get; init; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; init; }
}
