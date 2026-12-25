using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.Domain.Models
{
    public class AuthUser
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "EmployeeReader";
        public bool IsActive { get; set; } = true;
    }
}
