using thefoodystore.Application.DTOs;

namespace thefoodystore.Application.Interfaces;

public interface IAuthService
{
    Task<ServiceResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<AuthResponse>> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> RevokeAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task<ServiceResult<UserProfileDto>> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> VerifyEmailAsync(VerifyEmailRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> ResendOtpAsync(ResendOtpRequest request, CancellationToken cancellationToken = default);
}