using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.Models;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace EmployeeManagement.Domain.Validation
{
    public static class EmployeeValidator
    {
        public static IReadOnlyCollection<string> Validate(Employee employee)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(employee.FirstName)) errors.Add("First name is required.");
            else if (employee.FirstName.Trim().Length > Constants.FirstNameMaxLength) errors.Add($"First name cannot exceed {Constants.FirstNameMaxLength} characters.");
            if (string.IsNullOrWhiteSpace(employee.LastName)) errors.Add("Last name is required.");
            else if (employee.LastName.Trim().Length > Constants.LastNameMaxLength) errors.Add($"Last name cannot exceed {Constants.LastNameMaxLength} characters.");
            if (string.IsNullOrWhiteSpace(employee.Email) || !MailAddress.TryCreate(employee.Email, out _)) errors.Add("A valid email address is required.");
            else if (employee.Email.Length > Constants.EmailMaxLength) errors.Add($"Email cannot exceed {Constants.EmailMaxLength} characters.");
            if (string.IsNullOrWhiteSpace(employee.PhoneNumber)) errors.Add("Phone number is required.");
            else if (employee.PhoneNumber.Length > Constants.PhoneNumberMaxLength) errors.Add($"Phone number cannot exceed {Constants.PhoneNumberMaxLength} characters.");
            if (employee.DepartmentId <= 0) errors.Add("A valid department is required.");
            if (employee.Salary <= 0) errors.Add("Salary must be greater than zero.");
            if (employee.DateOfJoining == default) errors.Add("Date of joining is required.");
            return errors;
        }
    }
}
