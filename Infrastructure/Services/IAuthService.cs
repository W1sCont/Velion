using System;
using Application.DTO;
using Domain;

namespace Infrastructure.Services;

public interface IAuthService
{
    Task RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<User> GetCurrentUserAsync(CancellationToken cancellationToken);
}
