using System;
using System.Collections.Generic;
using System.Text;
using EmployeeManagement.Domain.Models;
namespace EmployeeManagement.RepositoryLayer.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<int> CreateAsync(Employee employee, CancellationToken cancellationToken);
        Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<Employee?> GetByEmailAsync(string email, int? excludingEmployeeId, CancellationToken cancellationToken);
        Task<IReadOnlyList<Employee>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
        Task<int> CountAsync(CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Employee employee, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<IReadOnlyList<Employee>> SearchAsync(string searchTerm, CancellationToken cancellationToken);
    }
}
