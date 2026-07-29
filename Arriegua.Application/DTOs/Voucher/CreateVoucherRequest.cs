using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Voucher
{
    public class CreateVoucherRequest
    {
        public Guid EmployeeId { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Amount { get; set; }

        public decimal Discount { get; set; }
    }
}
