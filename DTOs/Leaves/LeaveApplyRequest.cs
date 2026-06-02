using System.ComponentModel.DataAnnotations;
using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.DTOs.Leaves;

public sealed class LeaveApplyRequest
{
    [Range(1, int.MaxValue)]
    public int EmployeeId { get; init; }

    public LeaveType LeaveType { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }

    [Required, MaxLength(500)]
    public string Reason { get; init; } = string.Empty;
}
