using Microsoft.Extensions.Logging;
using AddisEats.DTO;
using AddisEats.Entity;
using AddisEats.Data;

namespace AddisEats.Service;

public class AuthService : AuthServiceInterface
{
    // Replace with your Model / DbContext when wiring persistence
    private static readonly object SyncLock = new();

    private readonly TokenServiceInterface _tokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(TokenServiceInterface _tokenService, ILogger<AuthService> _logger)
    {
        this._tokenService = _tokenService;
        this._logger = _logger;
    }

    public Task<(bool Created, string? UserId, string? Error)> RegisterAsync(
    RegisterRequest request)
{
    var normalizedUsername =
        request.Username.Trim().ToLowerInvariant();

    var requestedRole = string.IsNullOrWhiteSpace(request.Role)
        ? "Customer"
        : request.Role.Trim();

    if (requestedRole is not "Customer" and not "Restaurant")
    {
        return Task.FromResult<(bool, string?, string?)>(
            (false, null, "Only Customer and Restaurant roles may be registered."));
    }

    lock (SyncLock)
    {
        if (UsersTable.users.Any(u =>
            u.Username.Equals(
                normalizedUsername,
                StringComparison.OrdinalIgnoreCase)))
        {
            _logger.LogWarning(
                "Registration rejected because username already exists");

            return Task.FromResult<(bool, string?, string?)>(
                (false, null, "Username is already taken."));
        }

        var user = new UserEntity
        {
            Username = normalizedUsername,
            Role = requestedRole
        };

        user.PasswordHash =
            _tokenService.HashPassword(user, request.Password);

        UsersTable.users.Add(user);

        _logger.LogInformation(
            "Created user record for UserId {UserId} with role {Role}",
            user.Id,
            user.Role);

        return Task.FromResult<(bool, string?, string?)>(
            (true, user.Id, null));
    }
}

    public Task<(bool Success, string? UserId, AuthResponse? Response)> LoginAsync(LoginRequest request)
    {
        var normalizedUsername = request.Username.Trim().ToLowerInvariant();

        lock (SyncLock)
        {
            var user = UsersTable.users.FirstOrDefault(u => u.Username.Equals(normalizedUsername, StringComparison.OrdinalIgnoreCase));
            if (user is null || !_tokenService.VerifyPassword(user, request.Password))
            {
                _logger.LogWarning("Invalid login credentials attempt");
                return Task.FromResult<(bool, string?, AuthResponse?)>((false, null, null));
            }

            var (accessToken, accessExpiresAt) = _tokenService.CreateAccessToken(user);
            var refreshTokenEntity = _tokenService.CreateRefreshToken(user.Id);
            user.RefreshTokens.Add(refreshTokenEntity);

            var response = new AuthResponse(
                accessToken,
                accessExpiresAt,
                refreshTokenEntity.Token,
                refreshTokenEntity.ExpiresAtUtc
            );

            _logger.LogInformation("Issued initial tokens for UserId {UserId}", user.Id);
            return Task.FromResult<(bool, string?, AuthResponse?)>((true, user.Id, response));
        }
    }

    public Task<(bool Success, string? UserId, AuthResponse? Response)> RefreshAsync(string refreshToken)
    {
        lock (SyncLock)
        {
            var user = UsersTable.users.FirstOrDefault(u => u.RefreshTokens.Any(rt => rt.Token == refreshToken));
            if (user is null)
            {
                _logger.LogWarning("Refresh failed: unknown refresh token");
                return Task.FromResult<(bool, string?, AuthResponse?)>((false, null, null));
            }

            var existingToken = user.RefreshTokens.First(rt => rt.Token == refreshToken);

            // Enforce single-use: reject if already revoked, already replaced, or expired
            if (!existingToken.IsActive || !string.IsNullOrEmpty(existingToken.ReplacedBy))
            {
                _logger.LogWarning("Refresh rejected for UserId {UserId}: token inactive or reused", user.Id);
                return Task.FromResult<(bool, string?, AuthResponse?)>((false, user.Id, null));
            }

            var (newAccessToken, newAccessExpiresAt) = _tokenService.CreateAccessToken(user);
            var newRefreshToken = _tokenService.CreateRefreshToken(user.Id);

            existingToken.RevokedAtUtc = DateTime.UtcNow;
            existingToken.ReplacedBy = newRefreshToken.Token;
            user.RefreshTokens.Add(newRefreshToken);

            var response = new AuthResponse(
                newAccessToken,
                newAccessExpiresAt,
                newRefreshToken.Token,
                newRefreshToken.ExpiresAtUtc
            );

            _logger.LogInformation("Rotated refresh token for UserId {UserId}", user.Id);
            return Task.FromResult<(bool, string?, AuthResponse?)>((true, user.Id, response));
        }
    }

    public Task<bool> LogoutAsync(string refreshToken)
    {
        lock (SyncLock)
        {
            var user = UsersTable.users.FirstOrDefault(u => u.RefreshTokens.Any(rt => rt.Token == refreshToken));
            if (user is null)
            {
                return Task.FromResult(false);
            }

            var tokenEntity = user.RefreshTokens.First(rt => rt.Token == refreshToken);
            if (!tokenEntity.IsRevoked)
            {
                tokenEntity.RevokedAtUtc = DateTime.UtcNow;
                _logger.LogInformation("Revoked session refresh token for UserId {UserId}", user.Id);
            }

            return Task.FromResult(true);
        }
    }

    public Task<int> RevokeAllRefreshTokensForUserAsync(string userId)
    {
        lock (SyncLock)
        {
            var user = UsersTable.users.FirstOrDefault(u => u.Id == userId);
            if (user is null)
            {
                return Task.FromResult(0);
            }

            var now = DateTime.UtcNow;
            var activeTokens = user.RefreshTokens.Where(rt => rt.IsActive).ToList();
            foreach (var token in activeTokens)
            {
                token.RevokedAtUtc = now;
            }

            _logger.LogInformation("Revoked {RevokedCount} active refresh tokens for UserId {UserId}", activeTokens.Count, user.Id);
            return Task.FromResult(activeTokens.Count);
        }
    }
}