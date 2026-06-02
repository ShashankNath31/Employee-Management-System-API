namespace EmployeeManagement.Api.DTOs.Employees;

public sealed class EmployeeResponse
{
    public int Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? PhoneNumber { get; init; }
    public string JobTitle { get; init; } = string.Empty;
    public DateOnly HireDate { get; init; }
    public decimal Salary { get; init; }
    public int DepartmentId { get; init; }
    public string DepartmentName { get; init; } = string.Empty;
    public string? UserId { get; init; }
}
