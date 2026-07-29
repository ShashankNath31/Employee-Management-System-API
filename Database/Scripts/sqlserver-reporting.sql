CREATE OR ALTER VIEW dbo.vw_employee_department_leave_summary AS
SELECT
    e.Id AS EmployeeId,
    CONCAT(e.FirstName, ' ', e.LastName) AS EmployeeName,
    e.Email,
    d.Id AS DepartmentId,
    d.Name AS DepartmentName,
    COUNT(l.Id) AS TotalLeaveRequests,
    SUM(CASE WHEN l.Status = 'Approved' THEN 1 ELSE 0 END) AS ApprovedLeaves,
    SUM(CASE WHEN l.Status = 'Pending' THEN 1 ELSE 0 END) AS PendingLeaves,
    SUM(CASE WHEN l.Status = 'Rejected' THEN 1 ELSE 0 END) AS RejectedLeaves,
    SUM(CASE WHEN l.Status = 'Cancelled' THEN 1 ELSE 0 END) AS CancelledLeaves
FROM dbo.Employees e
INNER JOIN dbo.Departments d ON d.Id = e.DepartmentId
LEFT JOIN dbo.Leaves l ON l.EmployeeId = e.Id
GROUP BY e.Id, e.FirstName, e.LastName, e.Email, d.Id, d.Name;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetEmployeeLeaveHistory
    @EmployeeId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        l.Id,
        l.EmployeeId,
        CONCAT(e.FirstName, ' ', e.LastName) AS EmployeeName,
        d.Name AS DepartmentName,
        l.LeaveType,
        l.StartDate,
        l.EndDate,
        l.Reason,
        l.Status,
        l.CreatedAtUtc,
        l.ReviewedAtUtc,
        l.ReviewedByUserId,
        l.ManagerComment
    FROM dbo.Leaves l
    INNER JOIN dbo.Employees e ON e.Id = l.EmployeeId
    INNER JOIN dbo.Departments d ON d.Id = e.DepartmentId
    WHERE l.EmployeeId = @EmployeeId
    ORDER BY l.CreatedAtUtc DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetDepartmentHeadcount
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.Id AS DepartmentId,
        d.Name AS DepartmentName,
        COUNT(e.Id) AS EmployeeCount
    FROM dbo.Departments d
    LEFT JOIN dbo.Employees e ON e.DepartmentId = d.Id
    GROUP BY d.Id, d.Name
    ORDER BY d.Name;
END;
GO
