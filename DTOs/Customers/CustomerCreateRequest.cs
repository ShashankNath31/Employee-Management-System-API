using System.ComponentModel.DataAnnotations;
using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.DTOs.Customers;

public sealed class CustomerCreateRequest
{
    [Required, MaxLength(24)]
    public string CustomerNumber { get; set; } = string.Empty;

    [Required, MaxLength(140)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(160)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? PhoneNumber { get; set; }

    public DateOnly DateOfBirth { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-18));
    public KycStatus KycStatus { get; set; } = KycStatus.Pending;
    public RiskCategory RiskCategory { get; set; } = RiskCategory.Low;

    [MaxLength(240)]
    public string? AddressLine { get; set; }
}
