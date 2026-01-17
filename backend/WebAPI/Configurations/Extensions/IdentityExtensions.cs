using DataAccessLayer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Presentation.Configurations.Extensions
{
    public static class IdentityExtensions
    {
        public static IServiceCollection AddIdentityHandlerAndStores(this IServiceCollection services)
        {
            services.AddIdentity<IdentityUser, IdentityRole>()
        .AddEntityFrameworkStores<ParkFinderMasterContext>()
        .AddDefaultTokenProviders();

            return services;
        }

        //Auth = Authentication + Authorization
        public static IServiceCollection AddIdentityAuth(this IServiceCollection services)
        {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "https://securetoken.google.com/hm-eshop-5bd01";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "https://securetoken.google.com/hm-eshop-5bd01",
            ValidateAudience = true,
            ValidAudience = "hm-eshop-5bd01",
            ValidateLifetime = true
        };
    });

            return services;
        }
    }
}
