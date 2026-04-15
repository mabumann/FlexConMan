namespace FlexConMan.Shared.Infrastructure.Auth;

public class JwtSettings
{
    public const string SectionName = "JwtSettings";

    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "FlexConMan";
    public string Audience { get; set; } = "FlexConMan";
    public int ExpirationMinutes { get; set; } = 60;
    public int RefreshTokenExpirationDays { get; set; } = 7;
}
