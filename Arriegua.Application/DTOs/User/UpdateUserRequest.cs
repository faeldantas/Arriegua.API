using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.User
{
    public class UpdateUserRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public Guid RoleId { get; set; }
    }
}
