using Dapper;
using EmployeeManagement.Domain.Models;
using EmployeeManagement.RepositoryLayer.Database;
using EmployeeManagement.RepositoryLayer.Interfaces;

namespace EmployeeManagement.RepositoryLayer.Repositories
{
    public sealed class AuthUserRepository(IDbConnectionFactory connectionFactory) : IAuthUserRepository
    {
        public async Task<AuthUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
        {
            const string sql = "SELECT UserId, Username, PasswordHash, Role, IsActive FROM AuthUsers WHERE Username = @Username;";
            using var connection = connectionFactory.CreateConnection();
            var command = new CommandDefinition(sql, new { Username = username }, cancellationToken: cancellationToken);
            return await connection.QuerySingleOrDefaultAsync<AuthUser>(command);
        }
    }
}
