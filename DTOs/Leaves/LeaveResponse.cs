using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.DTOs.Leaves;

public sealed class LeaveResponse
{
    public int Id { get; init; }
    public int EmployeeId { get; init; }
    public string EmployeeName { get; init; } = string.Empty;
    public LeaveType LeaveType { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public string Reason { get; init; } = string.Empty;
    public LeaveStatus Status { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? ReviewedAtUtc { get; init; }
    public string? ReviewedByUserId { get; init; }
    public string? ManagerComment { get; init; }
}
