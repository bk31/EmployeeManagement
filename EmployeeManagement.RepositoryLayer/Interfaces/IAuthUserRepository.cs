using EmployeeManagement.Domain.Models;

namespace EmployeeManagement.RepositoryLayer.Interfaces
{
    public interface IAuthUserRepository
    {
        Task<AuthUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken);
    }
}
