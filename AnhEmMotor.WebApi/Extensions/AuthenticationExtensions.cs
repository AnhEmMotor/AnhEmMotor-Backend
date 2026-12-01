using Domain.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace WebAPI.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAuthentication(
            options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(
                options =>
                {
                    var jwtKey = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key missing");
                    options.SaveToken = true;
                    options.RequireHttpsMetadata = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ClockSkew = TimeSpan.Zero,
                        ValidIssuer = configuration["Jwt:Issuer"],
                        ValidAudience = configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                        RoleClaimType = "role",
                        NameClaimType = JwtRegisteredClaimNames.Name
                    };
                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived =
                            context =>
                            {
                                var accessToken = context.Request.Query["access_token"];
                                var path = context.HttpContext.Request.Path;
                                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                                {
                                    context.Token = accessToken;
                                }
                                return Task.CompletedTask;
                            },
                        OnTokenValidated =
                            async context =>
                            {
                                var userManager = context.HttpContext.RequestServices
                                    .GetRequiredService<UserManager<ApplicationUser>>();
                                var userId = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                                if (string.IsNullOrEmpty(userId))
                                {
                                    context.Fail("Unauthorized");
                                    return;
                                }
                                var user = await userManager.FindByIdAsync(userId).ConfigureAwait(false);
                                if (user == null || user.DeletedAt is not null)
                                {
                                    context.Fail("Unauthorized");
                                    return;
                                }
                                var tokenSecurityStamp = context.Principal?.FindFirstValue(
                                    "AspNet.Identity.SecurityStamp");
                                if (string.Compare(tokenSecurityStamp, user.SecurityStamp) != 0)
                                {
                                    context.Fail("Unauthorized");
                                }
                            }
                    };
                });
        return services;
    }
}
