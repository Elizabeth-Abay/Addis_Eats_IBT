using System.ComponentModel.DataAnnotations;

namespace AddisEats.DTO;

public record RegisterRequest(
    [property: Required]
    [property: StringLength(100, MinimumLength = 3)]
    string Username,

    [property: Required]
    [property: StringLength(256, MinimumLength = 8)]
    string Password,

    [property: StringLength(30)]
    string? Role = null);

public record LoginRequest(
    [property: Required]
    [property: StringLength(100, MinimumLength = 3)]
    string Username,

    [property: Required]
    [property: StringLength(256, MinimumLength = 8)]
    string Password);

public record RefreshTokenRequest(
    [property: Required]
    [property: StringLength(2048, MinimumLength = 1)]
    string RefreshToken);

public record LogoutRequest(
    [property: Required]
    [property: StringLength(2048, MinimumLength = 1)]
    string? RefreshToken);


public sealed record AuthResponse(
    string AccessToken,
    DateTime AccessExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc
);