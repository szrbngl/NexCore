namespace NexCore.Auth.DTOs;
public record RegisterRequest(string FirstName, string LastName, string Email, string Password, string ConfirmPassword);
public record LoginRequest(string Email, string Password);
public record RefreshTokenRequest(string RefreshToken);
public record AuthResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt, UserDto User);
public record UserDto(Guid Id, string FullName, string Email, string Role, Guid? CompanyId);
public record ChangePasswordRequest(string CurrentPassword, string NewPassword, string ConfirmNewPassword);
