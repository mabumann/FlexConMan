using FlexConMan.IdentityService.Models;

namespace FlexConMan.IdentityService.Services;

public interface IJwtTokenService
{
    Task<(string AccessToken, string RefreshToken, DateTime ExpiresAt)> GenerateTokensAsync(
        User user,
        IList<string> roles);

    Task<(string AccessToken, string RefreshToken, DateTime ExpiresAt)?> RefreshTokenAsync(
        string refreshToken);

    Task RevokeRefreshTokenAsync(string refreshToken);
}
