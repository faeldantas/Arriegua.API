using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class User : AuditableEntity
    {
        public string Name { get; private set; }

        public string Email { get; private set; }

        public string PasswordHash { get; private set; }

        public bool Active { get; private set; }

        public Guid RoleId { get; private set; }

        public Role Role { get; private set; }

        private User() { }

        public User(
            string name,
            string email,
            string passwordHash,
            Guid roleId)
        {
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
            RoleId = roleId;
            Active = true;
        }

        public void ChangePassword(string passwordHash)
        {
            PasswordHash = passwordHash;

            SetUpdated();
        }

        public void ChangeRole(Guid roleId)
        {
            RoleId = roleId;

            SetUpdated();
        }

        public void Activate()
        {
            Active = true;

            SetUpdated();
        }

        public void Deactivate()
        {
            Active = false;

            SetUpdated();
        }
    }
}
