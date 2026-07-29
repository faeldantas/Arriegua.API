using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Role
{
    public class UpdateRoleRequest
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
