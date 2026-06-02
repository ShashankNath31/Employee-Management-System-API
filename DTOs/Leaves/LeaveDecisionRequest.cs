using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.DTOs.Leaves;

public sealed class LeaveDecisionRequest
{
    [MaxLength(500)]
    public string? ManagerComment { get; init; }
}
