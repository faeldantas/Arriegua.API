using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Transaction;

namespace Application.Interfaces.Services
{
    public interface IEmployeeTransactionService
    {
        Task<EmployeeTransactionResponse> CreateAsync(CreateEmployeeTransactionRequest request);

        Task<List<EmployeeTransactionResponse>> GetByEmployeeAsync(Guid employeeId);

        Task CancelAsync(Guid transactionId);
    }
}
