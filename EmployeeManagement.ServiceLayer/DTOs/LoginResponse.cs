using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.ServiceLayer.DTOs
{
    public sealed record LoginResponse(int UserId, string Username, string Role);

}
