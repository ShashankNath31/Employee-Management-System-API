using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.DTOs.Leaves;
using EmployeeManagement.Api.Exceptions;
using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Repositories.Interfaces;
using EmployeeManagement.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Services;

public sealed class LeaveService : ILeaveService
{
    private readonly IRepository<Leave> _leaves;
    private readonly IRepository<Employee> _employees;
    private readonly ApplicationDbContext _context;

    public LeaveService(IRepository<Leave> leaves, IRepository<Employee> employees, ApplicationDbContext context)
    {
        _leaves = leaves;
        _employees = employees;
        _context = context;
    }

    public async Task<IReadOnlyList<LeaveResponse>> GetAllAsync()
    {
        var leaves = await _leaves.ListAsync(
            include: query => query.Include(leave => leave.Employee));

        return leaves.Select(MapToResponse).ToList();
    }

    public async Task<IReadOnlyList<LeaveResponse>> GetByEmployeeAsync(int employeeId, string currentUserId, bool isAdmin)
    {
        var employee = await _employees.FirstOrDefaultAsync(employee => employee.Id == employeeId)
            ?? throw new NotFoundException("Employee was not found.");

        EnsureOwnEmployeeOrAdmin(employee, currentUserId, isAdmin);

        var leaves = await _leaves.ListAsync(
            leave => leave.EmployeeId == employeeId,
            query => query.Include(leave => leave.Employee));

        return leaves.Select(MapToResponse).ToList();
    }

    public async Task<LeaveResponse> ApplyAsync(LeaveApplyRequest request, string currentUserId, bool isAdmin)
    {
        ValidateDateRange(request.StartDate, request.EndDate);

        var employee = await _employees.FirstOrDefaultAsync(
            employee => employee.Id == request.EmployeeId,
            asNoTracking: false)
            ?? throw new NotFoundException("Employee was not found.");

        EnsureOwnEmployeeOrAdmin(employee, currentUserId, isAdmin);

        var overlappingLeaveExists = await _leaves.ExistsAsync(leave =>
            leave.EmployeeId == request.EmployeeId
            && leave.Status != LeaveStatus.Cancelled
            && leave.Status != LeaveStatus.Rejected
            && request.StartDate <= leave.EndDate
            && request.EndDate >= leave.StartDate);

        if (overlappingLeaveExists)
        {
            throw new ConflictException("An active leave request already overlaps this date range.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var leave = new Leave
        {
            EmployeeId = request.EmployeeId,
            LeaveType = request.LeaveType,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Reason = request.Reason.Trim(),
            Status = LeaveStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _leaves.AddAsync(leave);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        var created = await _leaves.FirstOrDefaultAsync(
            current => current.Id == leave.Id,
            query => query.Include(current => current.Employee))
            ?? leave;

        return MapToResponse(created);
    }

    public async Task<LeaveResponse> CancelAsync(int leaveId, string currentUserId, bool isAdmin)
    {
        var leave = await _leaves.FirstOrDefaultAsync(
            leave => leave.Id == leaveId,
            query => query.Include(current => current.Employee),
            asNoTracking: false)
            ?? throw new NotFoundException("Leave request was not found.");

        EnsureOwnEmployeeOrAdmin(leave.Employee!, currentUserId, isAdmin);

        if (leave.Status is LeaveStatus.Approved or LeaveStatus.Rejected)
        {
            throw new BadRequestException("Only pending leave requests can be cancelled.");
        }

        leave.Status = LeaveStatus.Cancelled;
        await _context.SaveChangesAsync();

        return MapToResponse(leave);
    }

    public async Task<LeaveResponse> ApproveAsync(int leaveId, LeaveDecisionRequest request, string managerUserId)
    {
        return await ReviewAsync(leaveId, LeaveStatus.Approved, request.ManagerComment, managerUserId);
    }

    public async Task<LeaveResponse> RejectAsync(int leaveId, LeaveDecisionRequest request, string managerUserId)
    {
        return await ReviewAsync(leaveId, LeaveStatus.Rejected, request.ManagerComment, managerUserId);
    }

    private async Task<LeaveResponse> ReviewAsync(
        int leaveId,
        LeaveStatus status,
        string? managerComment,
        string managerUserId)
    {
        var leave = await _leaves.FirstOrDefaultAsync(
            leave => leave.Id == leaveId,
            query => query.Include(current => current.Employee),
            asNoTracking: false)
            ?? throw new NotFoundException("Leave request was not found.");

        if (leave.Status != LeaveStatus.Pending)
        {
            throw new BadRequestException("Only pending leave requests can be reviewed.");
        }

        leave.Status = status;
        leave.ReviewedAtUtc = DateTime.UtcNow;
        leave.ReviewedByUserId = managerUserId;
        leave.ManagerComment = managerComment?.Trim();

        await _context.SaveChangesAsync();
        return MapToResponse(leave);
    }

    private static void ValidateDateRange(DateOnly startDate, DateOnly endDate)
    {
        if (startDate > endDate)
        {
            throw new BadRequestException("Start date cannot be later than end date.");
        }

        if (startDate < DateOnly.FromDateTime(DateTime.UtcNow.Date))
        {
            throw new BadRequestException("Leave cannot be applied for a past date.");
        }
    }

    private static void EnsureOwnEmployeeOrAdmin(Employee employee, string currentUserId, bool isAdmin)
    {
        if (!isAdmin && employee.UserId != currentUserId)
        {
            throw new ForbiddenException("You can manage leave only for your own employee profile.");
        }
    }

    private static LeaveResponse MapToResponse(Leave leave)
    {
        return new LeaveResponse
        {
            Id = leave.Id,
            EmployeeId = leave.EmployeeId,
            EmployeeName = leave.Employee is null
                ? string.Empty
                : $"{leave.Employee.FirstName} {leave.Employee.LastName}",
            LeaveType = leave.LeaveType,
            StartDate = leave.StartDate,
            EndDate = leave.EndDate,
            Reason = leave.Reason,
            Status = leave.Status,
            CreatedAtUtc = leave.CreatedAtUtc,
            ReviewedAtUtc = leave.ReviewedAtUtc,
            ReviewedByUserId = leave.ReviewedByUserId,
            ManagerComment = leave.ManagerComment
        };
    }
}
