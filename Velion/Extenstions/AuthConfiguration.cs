using System.Text;
using Domain;
using Infastructure.Security;
using Infrastructure.EF;
using Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Velion.Auth;

public static class AuthConfiguration
{
    public static void AddVelionAuthentication(this WebApplicationBuilder builder)
    {
        builder.Services.AddIdentityCore<User>(options => options.User.RequireUniqueEmail = true)
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddSignInManager();

        var secret = builder.Configuration["Jwt:SecretKey"];
        if (string.IsNullOrWhiteSpace(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
            throw new InvalidOperationException("Configure Jwt:SecretKey with at least 32 bytes.");

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
                    ValidateIssuerSigningKey = true
                };
            });

        builder.Services.AddAuthorization();
        builder.Services.AddScoped<JwtService>();

        builder.Services.AddScoped<IAuthContext, AuthContext>();
    }
}
