using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.DTOs.Customers;

public sealed class CustomerResponse
{
    public int Id { get; init; }
    public string CustomerNumber { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? PhoneNumber { get; init; }
    public DateOnly DateOfBirth { get; init; }
    public KycStatus KycStatus { get; init; }
    public RiskCategory RiskCategory { get; init; }
    public string? AddressLine { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}
