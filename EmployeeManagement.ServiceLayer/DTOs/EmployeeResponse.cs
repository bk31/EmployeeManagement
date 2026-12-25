using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.ServiceLayer.DTOs
{
    public sealed record EmployeeResponse(
    int EmployeeId, string FirstName, string LastName, string Email,
    string PhoneNumber, int DepartmentId, string? DepartmentName,
    decimal Salary, DateTime DateOfJoining, bool IsActive, DateTime CreatedDate);

    public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int PageNumber, int PageSize, int TotalCount)
    {
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
