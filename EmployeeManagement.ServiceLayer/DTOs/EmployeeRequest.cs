using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.ServiceLayer.DTOs
{
    public sealed record EmployeeRequest(
     string FirstName, string LastName, string Email, string PhoneNumber,
     int DepartmentId, decimal Salary, DateTime DateOfJoining);
}
