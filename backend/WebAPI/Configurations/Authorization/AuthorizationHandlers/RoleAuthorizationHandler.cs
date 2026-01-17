using Microsoft.AspNetCore.Authorization;
using Presentation.Configurations.Authorization.AuthorizationAttributes;
using System.Security.Claims;

namespace Presentation.Configurations.Authorization.AuthorizationHandlers
{
    public class RoleAuthorizationHandler : AuthorizationHandler<RoleAuthorizationAttribute>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, RoleAuthorizationAttribute requirement)
        {
            var roleClaim = context.User.FindFirst(c => c.Type == ClaimTypes.Role);

            if (roleClaim != null)
            {
                var role = roleClaim.Value.ToLower().Trim();
                var req_Role = requirement.Role.ToLower().Trim();
                if (role.Equals(req_Role))
                {
                    context.Succeed(requirement);
                }
            }
            return Task.CompletedTask;
        }
    }
}
