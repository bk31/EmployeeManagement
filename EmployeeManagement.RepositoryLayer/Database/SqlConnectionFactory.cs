using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EmployeeManagement.RepositoryLayer.Database
{

    public sealed class SqlConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
    {
        public IDbConnection CreateConnection()
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
            return new SqlConnection(connectionString);
        }
    }
}

