using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.User
{
    public class UserResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool Active { get; set; }

        public Guid RoleId { get; set; }

        public string RoleName { get; set; } = string.Empty;
    }
}
