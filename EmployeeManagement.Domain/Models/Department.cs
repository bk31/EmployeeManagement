using EmployeeManagement.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Domain.Models
{
    public sealed class Department : BaseEntity
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
