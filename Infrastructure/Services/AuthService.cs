using Application;
using Application.DTO;
using Domain;
using Infastructure.Security;
using Infrastructure.EF;
using Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class AuthService(IAuthContext authContext,
                        ApplicationDbContext dbContext,
                        UserManager<User> users,
                        SignInManager<User> signIn,
                        JwtService jwt
                        ) : IAuthService
{
    public async Task<User> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        var user = await authContext.GetCurrentUserAsync(cancellationToken);
        if(user == null)
        {
            throw new VelionException(System.Net.HttpStatusCode.Unauthorized);
        }
        return user;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await users.FindByEmailAsync(request.Email.Trim());
        if (user is null)
            throw new VelionException(System.Net.HttpStatusCode.Unauthorized, "Invalid email or password.");

        var result = await signIn.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
            throw new VelionException(System.Net.HttpStatusCode.Unauthorized, "Invalid email or password.");

        return new LoginResponse(jwt.GenerateToken(user), ToAuthUser(user));
    }

    public async Task RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var user = new User
        {
            Email = request.Email.Trim(),
            Nickname = request.Nickname.Trim(),
            Phone = request.Phone
        };

        if (await dbContext.Users.AnyAsync(item => item.Phone == request.Phone, cancellationToken))
            throw new VelionException(System.Net.HttpStatusCode.Conflict, "An account already uses this phone number." );

        var result = await users.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(error => error.Description).ToArray();

            throw new VelionException(System.Net.HttpStatusCode.BadRequest, string.Join(" ", errors) );
        }
    }


    private static AuthUser ToAuthUser(User user) =>
        new(user.Id, user.Email!, user.Nickname!, user.Role.ToString());
}
