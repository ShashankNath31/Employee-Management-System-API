using EmployeeManagement.Api.DTOs.Leaves;

namespace EmployeeManagement.Api.Services.Interfaces;

public interface ILeaveService
{
    Task<IReadOnlyList<LeaveResponse>> GetAllAsync();
    Task<IReadOnlyList<LeaveResponse>> GetByEmployeeAsync(int employeeId, string currentUserId, bool isAdmin);
    Task<LeaveResponse> ApplyAsync(LeaveApplyRequest request, string currentUserId, bool isAdmin);
    Task<LeaveResponse> CancelAsync(int leaveId, string currentUserId, bool isAdmin);
    Task<LeaveResponse> ApproveAsync(int leaveId, LeaveDecisionRequest request, string managerUserId);
    Task<LeaveResponse> RejectAsync(int leaveId, LeaveDecisionRequest request, string managerUserId);
}
