using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.User;

namespace Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<UserResponse> CreateAsync(CreateUserRequest request);

        Task<UserResponse> UpdateAsync(Guid id, UpdateUserRequest request);

        Task<UserResponse?> GetByIdAsync(Guid id);

        Task<List<UserResponse>> GetAllAsync();

        Task ChangePasswordAsync(Guid id, ChangePasswordRequest request);

        Task ActivateAsync(Guid id);

        Task DeactivateAsync(Guid id);
    }
}
