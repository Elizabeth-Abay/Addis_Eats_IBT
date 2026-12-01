using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AddisEats.DTO;
using AddisEats.Service;

using Microsoft.AspNetCore.RateLimiting;


namespace AddisEats.Controller;

[ApiController]
[Route("/auth")]
[Tags("Auth")]
public class AuthController : ControllerBase
{
    private readonly AuthServiceInterface _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AuthServiceInterface _authService, ILogger<AuthController> _logger)
    {
        this._authService = _authService;
        this._logger = _logger;
    }

    /// <summary>Registers a new user account.</summary>
    /// <param name="request">Registration credentials and optional role.</param>
    /// <response code="201">User registered successfully.</response>
    /// <response code="400">Invalid request or username already exists.</response>
    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("fixed-auth")]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Register([FromBody] RegisterRequest request)
    {
        var correlationId = HttpContext.TraceIdentifier;
        _logger.LogDebug("Registration attempt for CorrelationId {CorrelationId}", correlationId);

        if (request is null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            _logger.LogWarning("Registration rejected due to missing credentials for CorrelationId {CorrelationId}", correlationId);
            return BadRequest("Username and password are required.");
        }

        var (created, userId, error) = await _authService.RegisterAsync(request);
        if (!created)
        {
            _logger.LogWarning("Registration failed for CorrelationId {CorrelationId}: {Reason}", correlationId, error ?? "conflict");
            return BadRequest(error ?? "Unable to register user.");
        }

        _logger.LogInformation("User registered with UserId {UserId} for CorrelationId {CorrelationId}", userId, correlationId);
        return StatusCode(StatusCodes.Status201Created, new { userId, username = request.Username });
    }

    /// <summary>Authenticates a user and issues a 15-minute access token and opaque refresh token.</summary>
    /// <param name="request">Login credentials.</param>
    /// <response code="200">Authenticated; returns access and refresh token details.</response>
    /// <response code="401">Invalid credentials.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("fixed-auth")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var correlationId = HttpContext.TraceIdentifier;
        _logger.LogDebug("Login attempt for CorrelationId {CorrelationId}", correlationId);

        if (request is null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            _logger.LogWarning("Login rejected due to empty credentials for CorrelationId {CorrelationId}", correlationId);
            return Unauthorized();
        }

        var (success, userId, response) = await _authService.LoginAsync(request);
        if (!success || response is null)
        {
            _logger.LogWarning("Login failed for CorrelationId {CorrelationId}", correlationId);
            return Unauthorized();
        }

        _logger.LogInformation("Login succeeded for UserId {UserId} and CorrelationId {CorrelationId}", userId, correlationId);
        return Ok(response);
    }

    /// <summary>Rotates a single-use refresh token and issues a new token pair.</summary>
    /// <param name="request">Active refresh token.</param>
    /// <response code="200">Token rotated; returns new access and refresh tokens.</response>
    /// <response code="401">Refresh token is invalid, expired, revoked, or already reused.</response>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Refresh([FromBody] RefreshTokenRequest request)
    {
        var correlationId = HttpContext.TraceIdentifier;
        _logger.LogDebug("Token refresh attempt for CorrelationId {CorrelationId}", correlationId);

        if (request is null || string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            _logger.LogWarning("Token refresh rejected due to missing token for CorrelationId {CorrelationId}", correlationId);
            return Unauthorized();
        }

        var (success, userId, response) = await _authService.RefreshAsync(request.RefreshToken);
        if (!success || response is null)
        {
            _logger.LogWarning("Token refresh failed or reuse detected for CorrelationId {CorrelationId}", correlationId);
            return Unauthorized();
        }

        _logger.LogInformation("Token rotated for UserId {UserId} and CorrelationId {CorrelationId}", userId, correlationId);
        return Ok(response);
    }

    /// <summary>Revokes the provided refresh token to log out the session.</summary>
    /// <param name="request">Refresh token to revoke.</param>
    /// <response code="200">Logged out and refresh token revoked.</response>
    /// <response code="400">Refresh token is missing.</response>
    /// <response code="401">Caller is not authenticated.</response>
    [HttpPost("logout")]
    [Authorize]
    [EnableRateLimiting("fixed-auth")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> Logout([FromBody] LogoutRequest? request)
    {
        var correlationId = HttpContext.TraceIdentifier;
        _logger.LogDebug("Logout attempt for CorrelationId {CorrelationId}", correlationId);

        if (request is null || string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            _logger.LogWarning("Logout missing refresh token for CorrelationId {CorrelationId}", correlationId);
            return BadRequest("RefreshToken is required.");
        }

        var revoked = await _authService.LogoutAsync(request.RefreshToken);
        _logger.LogInformation("Logout processed (revoked={Revoked}) for CorrelationId {CorrelationId}", revoked, correlationId);

        return Ok(new { message = "Logged out" });
    }
}