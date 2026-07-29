using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Closing
{
    public class ClosingResponse
    {
        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public DateTime ClosingDate { get; set; }

        public decimal TotalValue { get; set; }
    }
}
