using System.ComponentModel.DataAnnotations;

namespace thefoodystore.Application.DTOs;

public record RegisterRequest(
    [Required, MaxLength(120)] string FullName,
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MinLength(8), MaxLength(100)] string Password,
    string? Role = null);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record RefreshTokenRequest(
    [Required] string RefreshToken);

public record VerifyEmailRequest(
    [Required, EmailAddress] string Email,
    [Required, StringLength(6, MinimumLength = 6)] string Otp);

public record ResendOtpRequest(
    [Required, EmailAddress] string Email);

public record UserProfileDto(
    Guid Id,
    string FullName,
    string Email,
    IReadOnlyList<string> Roles,
    bool IsEmailVerified = false);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAtUtc,
    UserProfileDto User);

public record ServiceResult<T>(
    bool Succeeded,
    T? Data = default,
    string? ErrorMessage = null,
    int StatusCode = 200)
{
    public static ServiceResult<T> Ok(T data) => new(true, data, null, 200);
    public static ServiceResult<T> Fail(string message, int statusCode = 400) => new(false, default, message, statusCode);
}