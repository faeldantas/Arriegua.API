using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Role
{
    public class RoleResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
