using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface IRoleRepository
    {
        Task<Role?> GetByIdAsync(Guid id);

        Task<Role?> GetByNameAsync(string name);

        Task<List<Role>> GetAllAsync();

        Task AddAsync(Role role);

        Task UpdateAsync(Role role);
    }
}
