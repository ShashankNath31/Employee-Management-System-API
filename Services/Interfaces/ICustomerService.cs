using EmployeeManagement.Api.DTOs.Customers;
using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.Services.Interfaces;

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerResponse>> GetAllAsync(KycStatus? kycStatus = null);
    Task<CustomerResponse> GetByIdAsync(int id);
    Task<CustomerResponse> CreateAsync(CustomerCreateRequest request);
    Task<CustomerResponse> UpdateAsync(int id, CustomerUpdateRequest request);
    Task<CustomerResponse> UpdateKycStatusAsync(int id, KycStatus status);
    Task DeleteAsync(int id);
}
