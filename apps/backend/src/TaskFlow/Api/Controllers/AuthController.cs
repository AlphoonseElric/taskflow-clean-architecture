using TaskFlow.Api.Mapping;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.UseCases;

namespace TaskFlow.Api.Controllers;

/// <summary>Handles user authentication operations (register, login).</summary>
[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    /// <summary>Registers a new user account.</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(OperationResponse<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        RegisterUserCommand command,
        [FromServices] RegisterUserHandler handler,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(handler);
        var result = await handler.HandleAsync(command, ct);
        return result.IsSuccess
            ? Created(new Uri($"api/users/{result.Value}", UriKind.Relative), new OperationResponse<Guid>(result.Value, "User registered successfully"))
            : result.Error.ToActionResult();
    }

    /// <summary>Authenticates a user and returns a JWT token.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        LoginUserCommand command,
        [FromServices] LoginUserHandler handler,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(handler);
        var result = await handler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok(result.Value) : result.Error.ToActionResult();
    }
}
