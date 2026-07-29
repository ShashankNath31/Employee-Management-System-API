using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.DTOs.Customers;

public sealed class CustomerKycUpdateRequest
{
    public KycStatus KycStatus { get; set; }
}
