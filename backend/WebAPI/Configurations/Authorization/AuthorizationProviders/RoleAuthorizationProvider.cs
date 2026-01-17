using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Presentation.Configurations.Authorization.AuthorizationAttributes;


namespace Presentation.Configurations.Authorization.AuthorizationProviders
{
    public class RoleAuthorizationProvider : IAuthorizationPolicyProvider
    {
        const string POLICY_PREFIX = "Role";
        public DefaultAuthorizationPolicyProvider FallbackPolicyProvider { get; set; }

        public RoleAuthorizationProvider(IOptions<AuthorizationOptions> options)
        {
            FallbackPolicyProvider = new DefaultAuthorizationPolicyProvider(options);
        }

        public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => FallbackPolicyProvider.GetDefaultPolicyAsync();

        public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => FallbackPolicyProvider.GetFallbackPolicyAsync();

        public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            if (policyName.StartsWith(POLICY_PREFIX, StringComparison.OrdinalIgnoreCase))
            {
                var role = policyName.Substring(POLICY_PREFIX.Length);
                if (!string.IsNullOrEmpty(role))
                {
                    var policy = new AuthorizationPolicyBuilder(JwtBearerDefaults.AuthenticationScheme);
                    policy.AddRequirements(new RoleAuthorizationAttribute(role));
                    return Task.FromResult<AuthorizationPolicy?>(policy.Build());
                }
            }
            return Task.FromResult<AuthorizationPolicy?>(null);
        }
    }
}
