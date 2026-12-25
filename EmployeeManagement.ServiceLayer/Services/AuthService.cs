using EmployeeManagement.Domain.Models;
using EmployeeManagement.RepositoryLayer.Interfaces;
using EmployeeManagement.ServiceLayer.DTOs;
using EmployeeManagement.ServiceLayer.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace EmployeeManagement.ServiceLayer.Services
{
    public sealed class AuthService(IAuthUserRepository users, IPasswordHasher<AuthUser> passwordHasher) : IAuthService
    {
        public async Task<LoginResponse?> ValidateCredentialsAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            var user = await users.GetByUsernameAsync(request.Username.Trim(), cancellationToken);
            if (user is null || !user.IsActive) return null;
            var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (verification == PasswordVerificationResult.Failed) return null;
            return new LoginResponse(user.UserId, user.Username, user.Role);
        }
    }
}
