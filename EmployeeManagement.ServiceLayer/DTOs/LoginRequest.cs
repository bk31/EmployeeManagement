using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.ServiceLayer.DTOs
{
    public sealed record LoginRequest(string Username, string Password);
}
