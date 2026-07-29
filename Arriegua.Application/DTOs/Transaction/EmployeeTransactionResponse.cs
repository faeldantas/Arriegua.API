using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Transaction
{
    public class EmployeeTransactionResponse
    {
        public Guid Id { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public string ItemName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Value { get; set; }

        public decimal Discount { get; set; }

        public bool IsCanceled { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
