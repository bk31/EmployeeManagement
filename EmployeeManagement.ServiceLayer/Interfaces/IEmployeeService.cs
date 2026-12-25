using EmployeeManagement.Domain.Common;
using EmployeeManagement.ServiceLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.ServiceLayer.Interfaces
{
    public interface IEmployeeService
    {
        Task<Result<int>> CreateAsync(EmployeeRequest request, CancellationToken cancellationToken);
        Task<Result<EmployeeResponse>> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<PagedResponse<EmployeeResponse>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
        Task<Result<bool>> UpdateAsync(int id, EmployeeRequest request, CancellationToken cancellationToken);
        Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<IReadOnlyList<EmployeeResponse>> SearchAsync(string searchTerm, CancellationToken cancellationToken);
    }
}
