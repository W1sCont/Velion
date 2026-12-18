using Domain;
using Infastructure.Security;
using Infrastructure.Security;
using Microsoft.AspNetCore.Identity;

namespace Velion.Auth;

public sealed class AuthContext(IHttpContextAccessor httpContextAccessor, UserManager<User> users) : IAuthContext
{
    public Task<User?> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        var principal = httpContextAccessor.HttpContext?.User;
        return principal?.Identity?.IsAuthenticated == true
            ? users.GetUserAsync(principal)
            : Task.FromResult<User?>(null);
    }
}