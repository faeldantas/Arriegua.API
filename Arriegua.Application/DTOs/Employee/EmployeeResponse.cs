using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Employee
{
    public class EmployeeResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Position { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public bool Active { get; set; }
    }
}
