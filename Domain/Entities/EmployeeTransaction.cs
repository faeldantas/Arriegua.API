using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class EmployeeTransaction : AuditableEntity
    {
        public Guid EmployeeId { get; private set; }

        public Employee Employee { get; private set; }

        public string ItemName { get; private set; }

        public string? Description { get; private set; }

        public decimal Value { get; private set; }

        public decimal Discount { get; private set; }

        public bool IsCanceled { get; private set; }

        public Guid? ClosingId { get; private set; }

        public Closing? Closing { get; private set; }

        private EmployeeTransaction() { }

        public EmployeeTransaction(
            Guid employeeId,
            string itemName,
            string? description,
            decimal value,
            decimal discount)
        {
            EmployeeId = employeeId;
            ItemName = itemName;
            Description = description;
            Value = value;
            Discount = discount;
            IsCanceled = false;
        }

        public void Cancel()
        {
            IsCanceled = true;

            SetUpdated();
        }
    }
}
