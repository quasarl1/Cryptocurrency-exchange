using CryptoExchange.Models;

public sealed class AuthDto
{
    public string AccessToken { get; init; } = default!;
    public string TokenType { get; init; } = "Bearer";
    public DateTimeOffset ExpiresAt { get; init; }
    public UserDto User { get; init; } = default!;
}