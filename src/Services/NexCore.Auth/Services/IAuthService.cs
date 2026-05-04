using NexCore.Auth.DTOs;
using NexCore.Shared.Common;
namespace NexCore.Auth.Services;
public interface IAuthService
{
    Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request);
    Task<Result<AuthResponse>> LoginAsync(LoginRequest request, string ipAddress);
    Task<Result<AuthResponse>> RefreshTokenAsync(string refreshToken, string ipAddress);
    Task<Result> RevokeTokenAsync(string refreshToken);
    Task<Result> ChangePasswordAsync(Guid userId, ChangePasswordRequest request);
}
