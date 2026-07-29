using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface IClosingRepository
    {
        Task<Closing?> GetByIdAsync(Guid id);

        Task<List<Closing>> GetByEmployeeAsync(Guid employeeId);

        Task AddAsync(Closing closing);
    }
}
