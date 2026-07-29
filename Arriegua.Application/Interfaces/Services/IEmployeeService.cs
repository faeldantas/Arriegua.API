using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Employee;

namespace Application.Interfaces.Services
{
    public interface IEmployeeService
    {
        Task<EmployeeResponse> CreateAsync(CreateEmployeeRequest request);

        Task<EmployeeResponse> UpdateAsync(Guid id, UpdateEmployeeRequest request);

        Task<EmployeeResponse?> GetByIdAsync(Guid id);

        Task<List<EmployeeResponse>> GetAllAsync();

        Task ActivateAsync(Guid id);

        Task DeactivateAsync(Guid id);
    }
}
