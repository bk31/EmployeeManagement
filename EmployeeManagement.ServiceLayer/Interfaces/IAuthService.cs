using EmployeeManagement.ServiceLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.ServiceLayer.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse?> ValidateCredentialsAsync(LoginRequest request, CancellationToken cancellationToken);
    }

}
