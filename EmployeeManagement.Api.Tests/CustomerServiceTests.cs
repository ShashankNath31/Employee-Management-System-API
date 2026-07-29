using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.DTOs.Customers;
using EmployeeManagement.Api.Exceptions;
using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Repositories;
using EmployeeManagement.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Tests;

public sealed class CustomerServiceTests
{
    [Fact]
    public async Task CreateAsync_creates_customer_with_trimmed_normalized_values()
    {
        await using var context = CreateContext();
        var service = CreateService(context);
        var request = BuildCreateRequest(customerNumber: " c-1001 ", email: " customer@example.com ");

        var response = await service.CreateAsync(request);

        Assert.Equal("C-1001", response.CustomerNumber);
        Assert.Equal("Riya Sharma", response.FullName);
        Assert.Equal("customer@example.com", response.Email);
        Assert.Equal(KycStatus.Pending, response.KycStatus);
        Assert.Equal(RiskCategory.Medium, response.RiskCategory);
        Assert.True(response.CreatedAtUtc <= DateTime.UtcNow);
        Assert.Single(await context.Customers.ToListAsync());
    }

    [Fact]
    public async Task CreateAsync_rejects_duplicate_customer_number()
    {
        await using var context = CreateContext();
        var service = CreateService(context);
        await service.CreateAsync(BuildCreateRequest(customerNumber: "C-1001"));

        var exception = await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateAsync(BuildCreateRequest(customerNumber: "c-1001", email: "other@example.com")));

        Assert.Contains("customer number", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CreateAsync_rejects_duplicate_email()
    {
        await using var context = CreateContext();
        var service = CreateService(context);
        await service.CreateAsync(BuildCreateRequest(email: "customer@example.com"));

        var exception = await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateAsync(BuildCreateRequest(customerNumber: "C-2002", email: "customer@example.com")));

        Assert.Contains("email", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetAllAsync_filters_by_kyc_status_and_orders_newest_first()
    {
        await using var context = CreateContext();
        var older = BuildCustomer("C-1001", "older@example.com", KycStatus.Verified, DateTime.UtcNow.AddDays(-2));
        var newer = BuildCustomer("C-1002", "newer@example.com", KycStatus.Verified, DateTime.UtcNow.AddDays(-1));
        var pending = BuildCustomer("C-1003", "pending@example.com", KycStatus.Pending, DateTime.UtcNow);
        context.Customers.AddRange(older, newer, pending);
        await context.SaveChangesAsync();
        var service = CreateService(context);

        var verifiedCustomers = await service.GetAllAsync(KycStatus.Verified);

        Assert.Collection(
            verifiedCustomers,
            customer => Assert.Equal("C-1002", customer.CustomerNumber),
            customer => Assert.Equal("C-1001", customer.CustomerNumber));
    }

    [Fact]
    public async Task GetByIdAsync_returns_customer_when_found()
    {
        await using var context = CreateContext();
        var customer = BuildCustomer("C-1001", "customer@example.com", KycStatus.Pending, DateTime.UtcNow);
        context.Customers.Add(customer);
        await context.SaveChangesAsync();
        var service = CreateService(context);

        var response = await service.GetByIdAsync(customer.Id);

        Assert.Equal(customer.Id, response.Id);
        Assert.Equal("C-1001", response.CustomerNumber);
    }

    [Fact]
    public async Task GetByIdAsync_throws_when_customer_is_missing()
    {
        await using var context = CreateContext();
        var service = CreateService(context);

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(404));
    }

    [Fact]
    public async Task UpdateAsync_updates_editable_customer_fields()
    {
        await using var context = CreateContext();
        var customer = BuildCustomer("C-1001", "old@example.com", KycStatus.Pending, DateTime.UtcNow);
        context.Customers.Add(customer);
        await context.SaveChangesAsync();
        var service = CreateService(context);

        var response = await service.UpdateAsync(customer.Id, new CustomerUpdateRequest
        {
            FullName = "  Updated Customer  ",
            Email = "updated@example.com",
            PhoneNumber = " 9999999999 ",
            DateOfBirth = new DateOnly(1991, 3, 20),
            KycStatus = KycStatus.Verified,
            RiskCategory = RiskCategory.High,
            AddressLine = " Updated address "
        });

        Assert.Equal("Updated Customer", response.FullName);
        Assert.Equal("updated@example.com", response.Email);
        Assert.Equal("9999999999", response.PhoneNumber);
        Assert.Equal(KycStatus.Verified, response.KycStatus);
        Assert.Equal(RiskCategory.High, response.RiskCategory);
        Assert.Equal("Updated address", response.AddressLine);
    }

    [Fact]
    public async Task UpdateAsync_rejects_duplicate_email()
    {
        await using var context = CreateContext();
        var first = BuildCustomer("C-1001", "first@example.com", KycStatus.Pending, DateTime.UtcNow);
        var second = BuildCustomer("C-1002", "second@example.com", KycStatus.Pending, DateTime.UtcNow);
        context.Customers.AddRange(first, second);
        await context.SaveChangesAsync();
        var service = CreateService(context);

        await Assert.ThrowsAsync<ConflictException>(() => service.UpdateAsync(second.Id, new CustomerUpdateRequest
        {
            FullName = "Second Customer",
            Email = "first@example.com",
            DateOfBirth = new DateOnly(1990, 1, 1),
            KycStatus = KycStatus.Pending,
            RiskCategory = RiskCategory.Low
        }));
    }

    [Fact]
    public async Task UpdateKycStatusAsync_changes_only_kyc_status()
    {
        await using var context = CreateContext();
        var customer = BuildCustomer("C-1001", "customer@example.com", KycStatus.Pending, DateTime.UtcNow);
        context.Customers.Add(customer);
        await context.SaveChangesAsync();
        var service = CreateService(context);

        var response = await service.UpdateKycStatusAsync(customer.Id, KycStatus.Rejected);

        Assert.Equal(KycStatus.Rejected, response.KycStatus);
        Assert.Equal("C-1001", response.CustomerNumber);
    }

    [Fact]
    public async Task DeleteAsync_removes_existing_customer()
    {
        await using var context = CreateContext();
        var customer = BuildCustomer("C-1001", "customer@example.com", KycStatus.Pending, DateTime.UtcNow);
        context.Customers.Add(customer);
        await context.SaveChangesAsync();
        var service = CreateService(context);

        await service.DeleteAsync(customer.Id);

        Assert.Empty(await context.Customers.ToListAsync());
    }

    [Fact]
    public async Task DeleteAsync_throws_when_customer_is_missing()
    {
        await using var context = CreateContext();
        var service = CreateService(context);

        await Assert.ThrowsAsync<NotFoundException>(() => service.DeleteAsync(404));
    }

    private static CustomerService CreateService(ApplicationDbContext context)
    {
        return new CustomerService(new Repository<Customer>(context), context);
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private static CustomerCreateRequest BuildCreateRequest(
        string customerNumber = "C-1001",
        string email = "customer@example.com")
    {
        return new CustomerCreateRequest
        {
            CustomerNumber = customerNumber,
            FullName = "  Riya Sharma  ",
            Email = email,
            PhoneNumber = " 9876543210 ",
            DateOfBirth = new DateOnly(1994, 5, 10),
            KycStatus = KycStatus.Pending,
            RiskCategory = RiskCategory.Medium,
            AddressLine = " Mumbai branch address "
        };
    }

    private static Customer BuildCustomer(
        string customerNumber,
        string email,
        KycStatus kycStatus,
        DateTime createdAtUtc)
    {
        return new Customer
        {
            CustomerNumber = customerNumber,
            FullName = "Test Customer",
            Email = email,
            PhoneNumber = "9876543210",
            DateOfBirth = new DateOnly(1990, 1, 1),
            KycStatus = kycStatus,
            RiskCategory = RiskCategory.Low,
            AddressLine = "Test address",
            CreatedAtUtc = createdAtUtc
        };
    }
}
