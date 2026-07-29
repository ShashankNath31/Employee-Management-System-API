using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.DTOs.Customers;
using EmployeeManagement.Api.Exceptions;
using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Repositories.Interfaces;
using EmployeeManagement.Api.Services.Interfaces;

namespace EmployeeManagement.Api.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly IRepository<Customer> _customers;
    private readonly ApplicationDbContext _context;

    public CustomerService(IRepository<Customer> customers, ApplicationDbContext context)
    {
        _customers = customers;
        _context = context;
    }

    public async Task<IReadOnlyList<CustomerResponse>> GetAllAsync(KycStatus? kycStatus = null)
    {
        var customers = await _customers.ListAsync(
            predicate: kycStatus.HasValue
                ? customer => customer.KycStatus == kycStatus.Value
                : null);

        return customers
            .OrderByDescending(customer => customer.CreatedAtUtc)
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<CustomerResponse> GetByIdAsync(int id)
    {
        var customer = await _customers.FirstOrDefaultAsync(customer => customer.Id == id);

        return customer is null
            ? throw new NotFoundException("Customer was not found.")
            : MapToResponse(customer);
    }

    public async Task<CustomerResponse> CreateAsync(CustomerCreateRequest request)
    {
        var customerNumber = request.CustomerNumber.Trim().ToUpperInvariant();
        var email = request.Email.Trim();

        if (await _customers.ExistsAsync(customer => customer.CustomerNumber == customerNumber))
        {
            throw new ConflictException("A customer with this customer number already exists.");
        }

        if (await _customers.ExistsAsync(customer => customer.Email == email))
        {
            throw new ConflictException("A customer with this email already exists.");
        }

        var customer = new Customer
        {
            CustomerNumber = customerNumber,
            FullName = request.FullName.Trim(),
            Email = email,
            PhoneNumber = request.PhoneNumber?.Trim(),
            DateOfBirth = request.DateOfBirth,
            KycStatus = request.KycStatus,
            RiskCategory = request.RiskCategory,
            AddressLine = request.AddressLine?.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        await _customers.AddAsync(customer);
        await _context.SaveChangesAsync();

        return MapToResponse(customer);
    }

    public async Task<CustomerResponse> UpdateAsync(int id, CustomerUpdateRequest request)
    {
        var customer = await _customers.FirstOrDefaultAsync(customer => customer.Id == id, asNoTracking: false)
            ?? throw new NotFoundException("Customer was not found.");

        var email = request.Email.Trim();
        if (await _customers.ExistsAsync(existing => existing.Id != id && existing.Email == email))
        {
            throw new ConflictException("A customer with this email already exists.");
        }

        customer.FullName = request.FullName.Trim();
        customer.Email = email;
        customer.PhoneNumber = request.PhoneNumber?.Trim();
        customer.DateOfBirth = request.DateOfBirth;
        customer.KycStatus = request.KycStatus;
        customer.RiskCategory = request.RiskCategory;
        customer.AddressLine = request.AddressLine?.Trim();

        await _context.SaveChangesAsync();
        return MapToResponse(customer);
    }

    public async Task<CustomerResponse> UpdateKycStatusAsync(int id, KycStatus status)
    {
        var customer = await _customers.FirstOrDefaultAsync(customer => customer.Id == id, asNoTracking: false)
            ?? throw new NotFoundException("Customer was not found.");

        customer.KycStatus = status;

        await _context.SaveChangesAsync();
        return MapToResponse(customer);
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await _customers.FirstOrDefaultAsync(customer => customer.Id == id, asNoTracking: false)
            ?? throw new NotFoundException("Customer was not found.");

        _customers.Delete(customer);
        await _context.SaveChangesAsync();
    }

    private static CustomerResponse MapToResponse(Customer customer)
    {
        return new CustomerResponse
        {
            Id = customer.Id,
            CustomerNumber = customer.CustomerNumber,
            FullName = customer.FullName,
            Email = customer.Email,
            PhoneNumber = customer.PhoneNumber,
            DateOfBirth = customer.DateOfBirth,
            KycStatus = customer.KycStatus,
            RiskCategory = customer.RiskCategory,
            AddressLine = customer.AddressLine,
            CreatedAtUtc = customer.CreatedAtUtc
        };
    }
}
