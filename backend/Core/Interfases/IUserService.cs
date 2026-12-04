using Core.DTOs;
using Core.Entities;

namespace Core.Interfases;

public interface IUserService
{
    // Returns the user when the credentials are valid, or null otherwise
    Task<User> AuthenticateAsync(string userName, string password);
    Task<IEnumerable<UserResponse>> GetAllAsync();
    Task<UserResponse> GetByIdAsync(int id);
    Task<UserResponse> CreateAsync(CreateUserRequest request);
    Task UpdateAsync(int id, UpdateUserRequest request);
    Task DeleteAsync(int id);
}
