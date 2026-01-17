using Microsoft.AspNetCore.Authorization;

namespace Presentation.Configurations.Authorization.AuthorizationAttributes
{
    public class RoleAuthorizationAttribute : AuthorizeAttribute, IAuthorizationRequirement,
                                              IAuthorizationRequirementData
    {
        public string Role { get; set; }
        public RoleAuthorizationAttribute(string role) => Role = role;
        public IEnumerable<IAuthorizationRequirement> GetRequirements()
        {
            yield return this;
        }
    }
}
