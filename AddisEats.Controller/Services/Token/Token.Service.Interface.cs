using AddisEats.Entity;

namespace AddisEats.Service;

public interface TokenServiceInterface
{
    string HashPassword(UserEntity user, string password);
    bool VerifyPassword(UserEntity user, string password);
    (string Token, DateTime ExpiresAtUtc) CreateAccessToken(UserEntity user);
    RefreshTokenEntity CreateRefreshToken(string userId);
}