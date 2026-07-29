using Application.DTOs.Transaction;
using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Voucher;

namespace Application.Interfaces.Services
{
    public interface IVoucherService
    {
        Task<VoucherResponse> CreateAsync(CreateVoucherRequest request);

        Task<List<VoucherResponse>> GetByEmployeeAsync(Guid employeeId);

        Task CancelAsync(Guid transactionId);
    }
}
