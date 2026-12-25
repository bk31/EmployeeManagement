using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Models;
using EmployeeManagement.Domain.Validation;
using EmployeeManagement.RepositoryLayer.Interfaces;
using EmployeeManagement.ServiceLayer.DTOs;
using EmployeeManagement.ServiceLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagement.ServiceLayer.Services
{
    public sealed class EmployeeService(IEmployeeRepository repository) : IEmployeeService
    {
        public async Task<Result<int>> CreateAsync(EmployeeRequest request, CancellationToken cancellationToken)
        {
            var employee = MapToEntity(request);
            var errors = EmployeeValidator.Validate(employee);
            if (errors.Count > 0) return Result<int>.Failure(errors.ToArray());
            if (await repository.GetByEmailAsync(employee.Email, null, cancellationToken) is not null)
                return Result<int>.Failure("An active employee with this email already exists.");
            var id = await repository.CreateAsync(employee, cancellationToken);
            return Result<int>.Success(id);
        }

        public async Task<Result<EmployeeResponse>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var employee = await repository.GetByIdAsync(id, cancellationToken);
            return employee is null ? Result<EmployeeResponse>.Failure("Employee was not found.") : Result<EmployeeResponse>.Success(MapToResponse(employee));
        }

        public async Task<PagedResponse<EmployeeResponse>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, Constants.MaxPageSize);
            var employees = await repository.GetAllAsync(pageNumber, pageSize, cancellationToken);
            var count = await repository.CountAsync(cancellationToken);
            return new PagedResponse<EmployeeResponse>(employees.Select(MapToResponse).ToList(), pageNumber, pageSize, count);
        }

        public async Task<Result<bool>> UpdateAsync(int id, EmployeeRequest request, CancellationToken cancellationToken)
        {
            var existing = await repository.GetByIdAsync(id, cancellationToken);
            if (existing is null) return Result<bool>.Failure("Employee was not found.");
            var updated = MapToEntity(request);
            updated.EmployeeId = id;
            updated.CreatedDate = existing.CreatedDate;
            var errors = EmployeeValidator.Validate(updated);
            if (errors.Count > 0) return Result<bool>.Failure(errors.ToArray());
            if (await repository.GetByEmailAsync(updated.Email, id, cancellationToken) is not null)
                return Result<bool>.Failure("Another active employee already uses this email.");
            var success = await repository.UpdateAsync(updated, cancellationToken);
            return success ? Result<bool>.Success(true) : Result<bool>.Failure("Employee could not be updated.");
        }

        public async Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var success = await repository.DeleteAsync(id, cancellationToken);
            return success ? Result<bool>.Success(true) : Result<bool>.Failure("Employee was not found.");
        }

        public async Task<IReadOnlyList<EmployeeResponse>> SearchAsync(string searchTerm, CancellationToken cancellationToken)
        {
            var employees = await repository.SearchAsync(searchTerm.Trim(), cancellationToken);
            return employees.Select(MapToResponse).ToList();
        }

        private static Employee MapToEntity(EmployeeRequest request) => new()
        {
            FirstName = request.FirstName?.Trim() ?? string.Empty,
            LastName = request.LastName?.Trim() ?? string.Empty,
            Email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty,
            PhoneNumber = request.PhoneNumber?.Trim() ?? string.Empty,
            DepartmentId = request.DepartmentId,
            Salary = request.Salary,
            DateOfJoining = request.DateOfJoining,
            IsActive = true
        };

        private static EmployeeResponse MapToResponse(Employee e) => new(
            e.EmployeeId, e.FirstName, e.LastName, e.Email, e.PhoneNumber,
            e.DepartmentId, e.DepartmentName, e.Salary, e.DateOfJoining, e.IsActive, e.CreatedDate);
    }
}
