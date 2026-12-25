using EmployeeManagement.Domain.Models;
using Dapper;
using EmployeeManagement.RepositoryLayer.Database;
using EmployeeManagement.RepositoryLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.RepositoryLayer.Repositories
{

    public sealed class EmployeeRepository(IDbConnectionFactory connectionFactory) : IEmployeeRepository
    {
        public async Task<int> CreateAsync(Employee employee, CancellationToken cancellationToken)
        {
            const string sql = @"INSERT INTO dbo.Employees
            (FirstName, LastName, Email, PhoneNumber, DepartmentId, Salary, DateOfJoining, IsActive)
            OUTPUT INSERTED.EmployeeId
            VALUES (@FirstName, @LastName, @Email, @PhoneNumber, @DepartmentId, @Salary, @DateOfJoining, 1);";
            using var connection = connectionFactory.CreateConnection();
            var command = new CommandDefinition(sql, employee, cancellationToken: cancellationToken);
            return await connection.ExecuteScalarAsync<int>(command);
        }

        public async Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            const string sql = @"SELECT e.EmployeeId, e.FirstName, e.LastName, e.Email, e.PhoneNumber,
            e.DepartmentId, e.Salary, e.DateOfJoining, e.IsActive, e.CreatedDate, e.ModifiedDate,
            d.DepartmentName
            FROM dbo.Employees e INNER JOIN dbo.Departments d ON d.DepartmentId = e.DepartmentId
            WHERE e.EmployeeId = @Id AND e.IsActive = 1;";
            using var connection = connectionFactory.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Employee>(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
        }

        public async Task<Employee?> GetByEmailAsync(string email, int? excludingEmployeeId, CancellationToken cancellationToken)
        {
            const string sql = @"SELECT TOP (1) EmployeeId, Email FROM dbo.Employees
            WHERE Email = @Email AND IsActive = 1 AND (@ExcludingId IS NULL OR EmployeeId <> @ExcludingId);";
            using var connection = connectionFactory.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Employee>(new CommandDefinition(sql, new { Email = email, ExcludingId = excludingEmployeeId }, cancellationToken: cancellationToken));
        }

        public async Task<IReadOnlyList<Employee>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            const string sql = @"SELECT e.EmployeeId, e.FirstName, e.LastName, e.Email, e.PhoneNumber,
            e.DepartmentId, e.Salary, e.DateOfJoining, e.IsActive, e.CreatedDate, e.ModifiedDate, d.DepartmentName
            FROM dbo.Employees e INNER JOIN dbo.Departments d ON d.DepartmentId = e.DepartmentId
            WHERE e.IsActive = 1 ORDER BY e.EmployeeId
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";
            using var connection = connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<Employee>(new CommandDefinition(sql, new { Offset = (pageNumber - 1) * pageSize, PageSize = pageSize }, cancellationToken: cancellationToken));
            return rows.AsList();
        }

        public async Task<int> CountAsync(CancellationToken cancellationToken)
        {
            using var connection = connectionFactory.CreateConnection();
            return await connection.ExecuteScalarAsync<int>(new CommandDefinition("SELECT COUNT(1) FROM dbo.Employees WHERE IsActive = 1;", cancellationToken: cancellationToken));
        }

        public async Task<bool> UpdateAsync(Employee employee, CancellationToken cancellationToken)
        {
            const string sql = @"UPDATE dbo.Employees SET FirstName = @FirstName, LastName = @LastName,
            Email = @Email, PhoneNumber = @PhoneNumber, DepartmentId = @DepartmentId, Salary = @Salary,
            DateOfJoining = @DateOfJoining, ModifiedDate = SYSUTCDATETIME()
            WHERE EmployeeId = @EmployeeId AND IsActive = 1;";
            using var connection = connectionFactory.CreateConnection();
            var affected = await connection.ExecuteAsync(new CommandDefinition(sql, employee, cancellationToken: cancellationToken));
            return affected == 1;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            const string sql = @"UPDATE dbo.Employees SET IsActive = 0, ModifiedDate = SYSUTCDATETIME()
            WHERE EmployeeId = @Id AND IsActive = 1;";
            using var connection = connectionFactory.CreateConnection();
            var affected = await connection.ExecuteAsync(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
            return affected == 1;
        }

        public async Task<IReadOnlyList<Employee>> SearchAsync(string searchTerm, CancellationToken cancellationToken)
        {
            const string sql = @"SELECT e.EmployeeId, e.FirstName, e.LastName, e.Email, e.PhoneNumber,
            e.DepartmentId, e.Salary, e.DateOfJoining, e.IsActive, e.CreatedDate, e.ModifiedDate, d.DepartmentName
            FROM dbo.Employees e INNER JOIN dbo.Departments d ON d.DepartmentId = e.DepartmentId
            WHERE e.IsActive = 1 AND (e.FirstName LIKE @Term OR e.LastName LIKE @Term OR e.Email LIKE @Term)
            ORDER BY e.LastName, e.FirstName;";
            using var connection = connectionFactory.CreateConnection();
            var rows = await connection.QueryAsync<Employee>(new CommandDefinition(sql, new { Term = $"%{searchTerm}%" }, cancellationToken: cancellationToken));
            return rows.AsList();
        }
    }
}
