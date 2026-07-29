using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Closing;

namespace Application.Interfaces.Services
{
    public interface IClosingService
    {
        Task<ClosingResponse> ExecuteClosingAsync(Guid employeeId);

        Task<List<ClosingResponse>> GetByEmployeeAsync(Guid employeeId);
    }
}
