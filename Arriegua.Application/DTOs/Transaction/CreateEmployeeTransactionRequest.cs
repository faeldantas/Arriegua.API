using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Transaction
{
    public class CreateEmployeeTransactionRequest
    {
        public Guid EmployeeId { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Value { get; set; }

        public decimal Discount { get; set; }
    }
}
