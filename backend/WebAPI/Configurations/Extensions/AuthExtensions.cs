
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace Presentation.Configurations.Extensions
{
    public static class AuthExtensions
    {
        public static IServiceCollection AddAuth(this IServiceCollection services, WebApplicationBuilder builder)
        {
            services.AddAuthentication(options =>
            {
                // Ensure JWT Bearer is set as the default scheme
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
                {
                    options.SaveToken = true;
                    options.Authority = "https://securetoken.google.com/hm-eshop-5bd01";
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),  // Key from appsettings.json
                        ValidateIssuer = true,
                        ValidIssuer = "https://securetoken.google.com/hm-eshop-5bd01",
                        ValidateAudience = true,
                        ValidAudience = "hm-eshop-5bd01",
                        ValidateLifetime = false // Ensure token hasn't expired
                    };
                });

            services.AddAuthorization(options =>
            {
                options.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
                    .RequireAuthenticatedUser()
                    .Build();
                options.AddPolicy("AdminPolicy", policy =>
                policy.RequireRole("admin")
                .RequireClaim(ClaimTypes.Email, "admin@evizi.com"));
            });

            return services;
        }
    }
}
