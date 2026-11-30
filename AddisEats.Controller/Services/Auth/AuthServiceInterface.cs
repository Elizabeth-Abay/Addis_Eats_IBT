using AddisEats.DTO;

namespace AddisEats.Service;

public interface AuthServiceInterface
{
    Task<(bool Created, string? UserId, string? Error)> RegisterAsync(RegisterRequest request);
    Task<(bool Success, string? UserId, AuthResponse? Response)> LoginAsync(LoginRequest request);
    Task<(bool Success, string? UserId, AuthResponse? Response)> RefreshAsync(string refreshToken);
    Task<bool> LogoutAsync(string refreshToken);
    Task<int> RevokeAllRefreshTokensForUserAsync(string userId);
}