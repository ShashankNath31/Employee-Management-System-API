using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Models;

public sealed class Customer
{
    public int Id { get; set; }

    [MaxLength(24)]
    public string CustomerNumber { get; set; } = string.Empty;

    [MaxLength(140)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(160)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? PhoneNumber { get; set; }

    public DateOnly DateOfBirth { get; set; }
    public KycStatus KycStatus { get; set; } = KycStatus.Pending;
    public RiskCategory RiskCategory { get; set; } = RiskCategory.Low;

    [MaxLength(240)]
    public string? AddressLine { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
