using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Models;

public sealed class Department
{
    public int Id { get; set; }

    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
