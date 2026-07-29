using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Permission : AuditableEntity
    {
        public string Name { get; private set; }

        public string? Description { get; private set; }

        public ICollection<RolePermission> RolePermissions { get; private set; } = [];

        private Permission() { }

        public Permission(string name, string? description)
        {
            Name = name;
            Description = description;
        }

        public void Update(string name, string? description)
        {
            Name = name;
            Description = description;

            SetUpdated();
        }
    }
}
