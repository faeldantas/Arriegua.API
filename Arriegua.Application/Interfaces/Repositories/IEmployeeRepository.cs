using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IEmployeeRepository
    {
        Task<Employee?> GetByIdAsync(Guid id);

        Task<List<Employee>> GetAllAsync();

        Task<bool> ExistsByPhoneAsync(string phone);

        Task AddAsync(Employee employee);

        Task UpdateAsync(Employee employee);
    }
}
