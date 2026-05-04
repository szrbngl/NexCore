using Microsoft.EntityFrameworkCore;
using NexCore.Auth.Data;
using NexCore.Auth.DTOs;
using NexCore.Auth.Entities;
using NexCore.Shared.Common;
using StackExchange.Redis;
namespace NexCore.Auth.Services;
public class AuthService : IAuthService
{
    private readonly AuthDbContext _db;
    private readonly ITokenService _tokenService;
    private readonly IConnectionMultiplexer _redis;
    private readonly IConfiguration _config;

    public AuthService(AuthDbContext db, ITokenService tokenService, IConnectionMultiplexer redis, IConfiguration config)
    {
        _db = db; _tokenService = tokenService; _redis = redis; _config = config;
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        if (await _db.Users.AnyAsync(u => u.Email == request.Email.ToLower()))
            return Result<AuthResponse>.Failure("Bu email adresi zaten kayitli.", 409);

        if (request.Password != request.ConfirmPassword)
            return Result<AuthResponse>.Failure("Sifreler eslesmıyor.");

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return await CreateAuthResponseAsync(user, "127.0.0.1");
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, string ipAddress)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email.ToLower());
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Result<AuthResponse>.Failure("Email veya sifre hatali.", 401);

        if (!user.IsActive)
            return Result<AuthResponse>.Failure("Hesabiniz devre disi birakilmis.", 403);

        user.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return await CreateAuthResponseAsync(user, ipAddress);
    }

    public async Task<Result<AuthResponse>> RefreshTokenAsync(string refreshToken, string ipAddress)
    {
        var token = await _db.RefreshTokens.Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Token == refreshToken);

        if (token == null || !token.IsActive)
            return Result<AuthResponse>.Unauthorized("Refresh token gecersiz veya suresi dolmus.");

        token.IsRevoked = true;
        token.RevokedReason = "Rotated";
        await _db.SaveChangesAsync();
        return await CreateAuthResponseAsync(token.User, ipAddress);
    }

    public async Task<Result> RevokeTokenAsync(string refreshToken)
    {
        var token = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);
        if (token == null) return Result.NotFound("Token bulunamadi.");
        token.IsRevoked = true;
        token.RevokedReason = "Logout";
        await _db.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> ChangePasswordAsync(Guid userId, ChangePasswordRequest request)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Result.NotFound("Kullanici bulunamadi.");
        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
            return Result.Failure("Mevcut sifre yanlis.");
        if (request.NewPassword != request.ConfirmNewPassword)
            return Result.Failure("Yeni sifreler eslesmıyor.");
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        user.SetUpdated(userId);
        await _db.SaveChangesAsync();
        return Result.Success();
    }

    private async Task<Result<AuthResponse>> CreateAuthResponseAsync(User user, string ipAddress)
    {
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshTokenStr = _tokenService.GenerateRefreshToken();
        var expiryDays = int.Parse(_config["Jwt:RefreshExpiryDays"] ?? "7");

        var refreshToken = new RefreshToken
        {
            Token = refreshTokenStr,
            ExpiresAt = DateTime.UtcNow.AddDays(expiryDays),
            UserId = user.Id,
            IpAddress = ipAddress
        };
        _db.RefreshTokens.Add(refreshToken);

        // Redis'e session kaydet
        var db = _redis.GetDatabase();
        await db.StringSetAsync($"session:{user.Id}", accessToken, TimeSpan.FromMinutes(60));

        await _db.SaveChangesAsync();
        var userDto = new UserDto(user.Id, user.FullName, user.Email, user.Role, user.CompanyId);
        return Result<AuthResponse>.Success(new AuthResponse(accessToken, refreshTokenStr, refreshToken.ExpiresAt, userDto));
    }
}
