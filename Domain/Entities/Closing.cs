using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Closing : AuditableEntity
    {
        public Guid EmployeeId { get; private set; }

        public Employee Employee { get; private set; }

        public DateTime ClosingDate { get; private set; }

        public decimal TotalValue { get; private set; }

        public ICollection<EmployeeTransaction> Transactions { get; private set; } = [];

        private Closing() { }

        public Closing(
            Guid employeeId,
            DateTime closingDate,
            decimal totalValue)
        {
            EmployeeId = employeeId;
            ClosingDate = closingDate;
            TotalValue = totalValue;
        }
    }
}
