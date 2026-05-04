using NexCore.Auth.Entities;
namespace NexCore.Auth.Services;
public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    Guid? ValidateAccessToken(string token);
}
