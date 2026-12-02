using Microsoft.AspNetCore.Authorization;
using API.Security;
using Core.DTOs;
using Core.Entities;
using Core.Helpers;
using Core.Interfases;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly ILoggingService _loggingService;
    private readonly JwtTokenService _tokenService;

    public UserController(IUserRepository userRepository, ILoggingService loggingService, JwtTokenService tokenService)
    {
        _userRepository = userRepository;
        _loggingService = loggingService;
        _tokenService = tokenService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Auth([FromBody] LoginRequest request)
    {
        try
        {
            var user = await _userRepository.GetByUsrAsync(request.UserName);

            if (user is null || !PasswordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                _loggingService.LogInformation($"Failed login attempt for user '{request.UserName}'.");
                return Unauthorized(new { Code = 1, Message = "Invalid username or password" });
            }

            _loggingService.LogInformation($"User '{request.UserName}' authenticated successfully.");
            var (token, expiresAt) = _tokenService.CreateToken(user);
            return Ok(new { Code = 0, Message = "User authenticated successfully", Token = token, ExpiresAt = expiresAt });
        }
        catch (Exception ex)
        {
            var message = "There was an issue authenticating the user. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetAll()
    {
        try
        {
            var users = await _userRepository.GetAllAsync();
            return Ok(users.Select(ToResponse));
        }
        catch (Exception ex)
        {
            var message = "There was an issue retrieving the users. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponse>> GetById(int id)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user is null)
                return NotFound();

            return Ok(ToResponse(user));
        }
        catch (Exception ex)
        {
            var message = "There was an issue retrieving the user. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponse>> Create([FromBody] CreateUserRequest request)
    {
        try
        {
            if (await _userRepository.GetByUsrAsync(request.UserName) is not null)
                return Conflict(new { Message = $"User '{request.UserName}' already exists." });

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
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, ToResponse(user));
        }
        catch (Exception ex)
        {
            var message = "There was an issue creating the user. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateUserRequest request)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user is null)
                return NotFound();

            user.UserName = request.UserName;
            if (!string.IsNullOrEmpty(request.Password))
                user.PasswordHash = PasswordHasher.HashPassword(request.Password);
            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            _loggingService.LogInformation($"User updated: {user.Id} '{user.UserName}'.");
            return NoContent();
        }
        catch (Exception ex)
        {
            var message = "There was an issue updating the user. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _userRepository.DeleteAsync(id);

            _loggingService.LogInformation($"User deleted: {id}.");
            return NoContent();
        }
        catch (Exception ex)
        {
            var message = "There was an issue deleting the user. Please try again later.";
            _loggingService.LogError(message, ex);
            return StatusCode(500, new { Message = message });
        }
    }

    private static UserResponse ToResponse(User user) => new()
    {
        Id = user.Id,
        UserName = user.UserName,
        CreatedAt = user.CreatedAt,
        UpdatedAt = user.UpdatedAt
    };
}