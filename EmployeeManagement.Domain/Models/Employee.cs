using EmployeeManagement.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Domain.Models
{
    public class Employee : BaseEntity
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public decimal Salary { get; set; }
        public DateTime DateOfJoining { get; set; }
        public bool IsActive { get; set; } = true;
        public string? DepartmentName { get; set; }
    }
}
