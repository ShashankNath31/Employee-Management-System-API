using Microsoft.AspNetCore.Identity;

namespace EmployeeManagement.Api.Models;

public sealed class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public Employee? Employee { get; set; }
}
