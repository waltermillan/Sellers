using Core.DTOs;
using Core.Entities;
using Core.Exceptions;
using Core.Helpers;
using Core.Interfases;

namespace Core.Services;

// Application logic for users. Passwords are only stored as hashes and
// the hash is never returned to the client.
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILoggingService _loggingService;

    public UserService(IUserRepository userRepository, ILoggingService loggingService)
    {
        _userRepository = userRepository;
        _loggingService = loggingService;
    }

    public async Task<User> AuthenticateAsync(string userName, string password)
    {
        var user = await _userRepository.GetByUsrAsync(userName);

        if (user is null || !PasswordHasher.VerifyPassword(password, user.PasswordHash))
        {
            _loggingService.LogInformation($"Failed login attempt for user '{userName}'.");
            return null;
        }

        _loggingService.LogInformation($"User '{userName}' authenticated successfully.");
        return user;
    }

    public async Task<IEnumerable<UserResponse>> GetAllAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users.Select(ToResponse);
    }

    public async Task<UserResponse> GetByIdAsync(int id)
    {
        return ToResponse(await GetExistingAsync(id));
    }

    public async Task<UserResponse> CreateAsync(CreateUserRequest request)
    {
        if (await _userRepository.GetByUsrAsync(request.UserName) is not null)
            throw new ConflictException($"User '{request.UserName}' already exists.");

        var now = DateTime.UtcNow;
        var user = new User
        {
            UserName = request.UserName,
            PasswordHash = PasswordHasher.HashPassword(request.Password),
            CreatedAt = now,
            UpdatedAt = now
        };

        await _userRepository.AddAsync(user);

        _loggingService.LogInformation($"User created: {user.Id} '{user.UserName}'.");
        return ToResponse(user);
    }

    public async Task UpdateAsync(int id, UpdateUserRequest request)
    {
        var user = await GetExistingAsync(id);

        user.UserName = request.UserName;

        // An empty password means "keep the current one"
        if (!string.IsNullOrEmpty(request.Password))
            user.PasswordHash = PasswordHasher.HashPassword(request.Password);

        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(user);

        _loggingService.LogInformation($"User updated: {user.Id} '{user.UserName}'.");
    }

    public async Task DeleteAsync(int id)
    {
        await GetExistingAsync(id);
        await _userRepository.DeleteAsync(id);

        _loggingService.LogInformation($"User deleted: {id}.");
    }

    private async Task<User> GetExistingAsync(int id)
    {
        return await _userRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"User {id} not found.");
    }

    private static UserResponse ToResponse(User user) => new()
    {
        Id = user.Id,
        UserName = user.UserName,
        CreatedAt = user.CreatedAt,
        UpdatedAt = user.UpdatedAt,
        Role = user.Role
    };
}
