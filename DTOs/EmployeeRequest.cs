namespace EmployeeCrudApi.DTOs;

public record EmployeeRequest(
    string FullName,
    string Email,
    string Department,
    string Position,
    decimal Salary
);
