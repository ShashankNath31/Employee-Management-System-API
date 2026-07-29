using EmployeeManagement.Api.DTOs.Customers;
using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerResponse>>> GetAll([FromQuery] KycStatus? kycStatus)
    {
        return Ok(await _customerService.GetAllAsync(kycStatus));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerResponse>> GetById(int id)
    {
        return Ok(await _customerService.GetByIdAsync(id));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
    public async Task<ActionResult<CustomerResponse>> Create(CustomerCreateRequest request)
    {
        var response = await _customerService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
    public async Task<ActionResult<CustomerResponse>> Update(int id, CustomerUpdateRequest request)
    {
        return Ok(await _customerService.UpdateAsync(id, request));
    }

    [HttpPut("{id:int}/kyc")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
    public async Task<ActionResult<CustomerResponse>> UpdateKycStatus(int id, CustomerKycUpdateRequest request)
    {
        return Ok(await _customerService.UpdateKycStatusAsync(id, request.KycStatus));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        await _customerService.DeleteAsync(id);
        return NoContent();
    }
}
