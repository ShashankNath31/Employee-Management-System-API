using System.Security.Claims;
using EmployeeManagement.Api.DTOs.Leaves;
using EmployeeManagement.Api.Exceptions;
using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class LeavesController : ControllerBase
{
    private readonly ILeaveService _leaveService;

    public LeavesController(ILeaveService leaveService)
    {
        _leaveService = leaveService;
    }

    [HttpGet]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<ActionResult<IReadOnlyList<LeaveResponse>>> GetAll()
    {
        return Ok(await _leaveService.GetAllAsync());
    }

    [HttpGet("employee/{employeeId:int}")]
    public async Task<ActionResult<IReadOnlyList<LeaveResponse>>> GetByEmployee(int employeeId)
    {
        return Ok(await _leaveService.GetByEmployeeAsync(employeeId, CurrentUserId(), IsManagerOrAdmin()));
    }

    [HttpPost("apply")]
    public async Task<ActionResult<LeaveResponse>> Apply(LeaveApplyRequest request)
    {
        var response = await _leaveService.ApplyAsync(request, CurrentUserId(), User.IsInRole(Roles.Admin));
        return CreatedAtAction(nameof(GetByEmployee), new { employeeId = response.EmployeeId }, response);
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<ActionResult<LeaveResponse>> Cancel(int id)
    {
        return Ok(await _leaveService.CancelAsync(id, CurrentUserId(), User.IsInRole(Roles.Admin)));
    }

    [HttpPut("{id:int}/approve")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<ActionResult<LeaveResponse>> Approve(int id, LeaveDecisionRequest request)
    {
        return Ok(await _leaveService.ApproveAsync(id, request, CurrentUserId()));
    }

    [HttpPut("{id:int}/reject")]
    [Authorize(Roles = Roles.AdminOrManager)]
    public async Task<ActionResult<LeaveResponse>> Reject(int id, LeaveDecisionRequest request)
    {
        return Ok(await _leaveService.RejectAsync(id, request, CurrentUserId()));
    }

    private string CurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new ForbiddenException("Authenticated user id was not found.");
    }

    private bool IsManagerOrAdmin()
    {
        return User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Manager);
    }
}
