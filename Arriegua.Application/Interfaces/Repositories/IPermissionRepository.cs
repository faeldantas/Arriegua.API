using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface IPermissionRepository
    {
        Task<Permission?> GetByIdAsync(Guid id);

        Task<Permission?> GetByNameAsync(string name);

        Task<List<Permission>> GetAllAsync();

        Task AddAsync(Permission permission);

        Task UpdateAsync(Permission permission);
    }
}
