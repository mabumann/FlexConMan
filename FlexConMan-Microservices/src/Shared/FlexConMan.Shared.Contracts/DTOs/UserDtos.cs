namespace FlexConMan.Shared.Contracts.DTOs;

public record UserDto(
    string Id,
    string Email,
    string Name,
    string Firstname,
    IEnumerable<string> Roles
);

public record LoginRequest(string Email, string Password);

public record LoginResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserDto User
);

public record RegisterRequest(
    string Email,
    string Password,
    string ConfirmPassword,
    string Name,
    string Firstname
);

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword,
    string ConfirmNewPassword
);

public record RefreshTokenRequest(string RefreshToken);

public record UpdateUserRequest(
    string? Name,
    string? Firstname
);

public record AssignRoleRequest(string RoleName);

public record UpdateRolesRequest(List<string> Roles);
