using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IEmployeeTransactionRepository
    {
        Task<EmployeeTransaction?> GetByIdAsync(Guid id);

        Task<List<EmployeeTransaction>> GetByEmployeeAsync(Guid employeeId);

        Task<List<EmployeeTransaction>> GetPendingByEmployeeAsync(Guid employeeId);

        Task AddAsync(EmployeeTransaction transaction);

        Task UpdateAsync(EmployeeTransaction transaction);
    }
}
