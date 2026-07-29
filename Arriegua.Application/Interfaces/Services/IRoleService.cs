using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Role;

namespace Application.Interfaces.Services
{
    public interface IRoleService
    {
        Task<RoleResponse> CreateAsync(CreateRoleRequest request);

        Task<RoleResponse> UpdateAsync(Guid id, UpdateRoleRequest request);

        Task<RoleResponse?> GetByIdAsync(Guid id);

        Task<List<RoleResponse>> GetAllAsync();

        Task AddPermissionAsync(Guid roleId, Guid permissionId);

        Task RemovePermissionAsync(Guid roleId, Guid permissionId);
    }
}
