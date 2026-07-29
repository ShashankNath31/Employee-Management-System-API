using System.ComponentModel.DataAnnotations;
using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.DTOs.Customers;

public sealed class CustomerUpdateRequest
{
    [Required, MaxLength(140)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(160)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? PhoneNumber { get; set; }

    public DateOnly DateOfBirth { get; set; }
    public KycStatus KycStatus { get; set; }
    public RiskCategory RiskCategory { get; set; }

    [MaxLength(240)]
    public string? AddressLine { get; set; }
}
