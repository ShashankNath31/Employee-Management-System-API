USE EmployeeManagementDB;

CREATE OR REPLACE VIEW vw_employee_department_leave_summary AS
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
FROM Employees e
INNER JOIN Departments d ON d.Id = e.DepartmentId
LEFT JOIN Leaves l ON l.EmployeeId = e.Id
GROUP BY e.Id, e.FirstName, e.LastName, e.Email, d.Id, d.Name;

DELIMITER //

CREATE PROCEDURE sp_GetEmployeeLeaveHistory(IN p_EmployeeId INT)
BEGIN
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
    FROM Leaves l
    INNER JOIN Employees e ON e.Id = l.EmployeeId
    INNER JOIN Departments d ON d.Id = e.DepartmentId
    WHERE l.EmployeeId = p_EmployeeId
    ORDER BY l.CreatedAtUtc DESC;
END //

CREATE PROCEDURE sp_GetDepartmentHeadcount()
BEGIN
    SELECT
        d.Id AS DepartmentId,
        d.Name AS DepartmentName,
        COUNT(e.Id) AS EmployeeCount
    FROM Departments d
    LEFT JOIN Employees e ON e.DepartmentId = d.Id
    GROUP BY d.Id, d.Name
    ORDER BY d.Name;
END //

DELIMITER ;
