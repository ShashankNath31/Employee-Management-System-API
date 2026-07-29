using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.DTOs.Auth;
using EmployeeManagement.Api.DTOs.Customers;
using EmployeeManagement.Api.DTOs.Departments;
using EmployeeManagement.Api.DTOs.Employees;
using EmployeeManagement.Api.DTOs.Leaves;
using EmployeeManagement.Api.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EmployeeManagement.Api.Tests;

public sealed class ApiSmokeTests : IClassFixture<ApiSmokeTestFactory>
{
    private readonly ApiSmokeTestFactory _factory;

    public ApiSmokeTests(ApiSmokeTestFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Protected_endpoint_requires_authentication()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/departments");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Health_and_readiness_endpoints_are_public()
    {
        using var client = _factory.CreateClient();

        var healthResponse = await client.GetAsync("/health");
        var readinessResponse = await client.GetAsync("/ready");

        Assert.Equal(HttpStatusCode.OK, healthResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readinessResponse.StatusCode);
    }

    [Fact]
    public async Task Auth_register_and_login_returns_jwt()
    {
        using var client = _factory.CreateClient();
        var registerRequest = BuildRegisterRequest("admin1@example.com");

        var registerResponse = await client.PostAsJsonAsync("/api/auth/register", registerRequest);
        var registerPayload = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = registerRequest.Email,
            Password = registerRequest.Password
        });
        var loginPayload = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(registerPayload?.Token));
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(loginPayload?.Token));
    }

    [Fact]
    public async Task Admin_can_create_department_employee_customer_and_leave()
    {
        using var client = _factory.CreateClient();
        var auth = await RegisterAdminAsync(client, "admin2@example.com");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);

        var departmentResponse = await client.PostAsJsonAsync("/api/departments", new DepartmentCreateRequest
        {
            Name = "Core Banking",
            Description = "Main banking operations"
        });
        var department = await departmentResponse.Content.ReadFromJsonAsync<DepartmentResponse>();

        var employeeResponse = await client.PostAsJsonAsync("/api/employees", new EmployeeCreateRequest
        {
            FirstName = "Aarav",
            LastName = "Mehta",
            Email = "aarav.mehta@example.com",
            PhoneNumber = "9999999999",
            JobTitle = "Support Analyst",
            HireDate = DateOnly.FromDateTime(DateTime.UtcNow.Date),
            Salary = 60000,
            DepartmentId = department!.Id,
            UserId = auth.UserId
        });
        var employee = await employeeResponse.Content.ReadFromJsonAsync<EmployeeResponse>();

        var customerResponse = await client.PostAsJsonAsync("/api/customers", new CustomerCreateRequest
        {
            CustomerNumber = "C-API-1001",
            FullName = "Riya Sharma",
            Email = "riya.sharma@example.com",
            PhoneNumber = "9888888888",
            DateOfBirth = new DateOnly(1994, 5, 10),
            KycStatus = KycStatus.Pending,
            RiskCategory = RiskCategory.Medium,
            AddressLine = "Mumbai"
        });
        var customer = await customerResponse.Content.ReadFromJsonAsync<CustomerResponse>();

        var leaveResponse = await client.PostAsJsonAsync("/api/leaves/apply", new LeaveApplyRequest
        {
            EmployeeId = employee!.Id,
            LeaveType = LeaveType.Casual,
            StartDate = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(1)),
            EndDate = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(2)),
            Reason = "Planned personal work"
        });

        Assert.Equal(HttpStatusCode.Created, departmentResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, employeeResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, customerResponse.StatusCode);
        Assert.Equal("C-API-1001", customer?.CustomerNumber);
        Assert.Equal(HttpStatusCode.Created, leaveResponse.StatusCode);
    }

    private static async Task<AuthResponse> RegisterAdminAsync(HttpClient client, string email)
    {
        var response = await client.PostAsJsonAsync("/api/auth/register", BuildRegisterRequest(email));
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<AuthResponse>()
            ?? throw new InvalidOperationException("Register response was empty.");
    }

    private static RegisterRequest BuildRegisterRequest(string email)
    {
        return new RegisterRequest
        {
            FullName = "Admin User",
            Email = email,
            Password = "Password123"
        };
    }
}

public sealed class ApiSmokeTestFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"ApiSmokeTests-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.AddDbContext<ApplicationDbContext>(options =>
                options
                    .UseInMemoryDatabase(_databaseName)
                    .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
        });
    }
}
