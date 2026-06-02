using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Models;

public sealed class Employee
{
    public int Id { get; set; }

    [MaxLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(80)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(160)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? PhoneNumber { get; set; }

    [MaxLength(100)]
    public string JobTitle { get; set; } = string.Empty;

    public DateOnly HireDate { get; set; }
    public decimal Salary { get; set; }
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public ICollection<Leave> Leaves { get; set; } = new List<Leave>();
}
