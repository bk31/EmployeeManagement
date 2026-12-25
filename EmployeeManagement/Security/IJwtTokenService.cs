using EmployeeManagement.ServiceLayer.DTOs;

namespace EmployeeManagement.WebAPI.Security
{
    public interface IJwtTokenService
    {
        string CreateToken(LoginResponse user);
    }
}
