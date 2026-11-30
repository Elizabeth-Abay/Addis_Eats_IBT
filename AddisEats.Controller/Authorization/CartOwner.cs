using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AddisEats.Entity;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Authorization;

public class CartOwnerRequirement : IAuthorizationRequirement { }

public class CartOwnerHandler : AuthorizationHandler<CartOwnerRequirement, CartEntity>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CartOwnerRequirement requirement,
        CartEntity resource)
    {
        var currentUserId = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? context.User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (context.User.IsInRole("Admin") ||
            (!string.IsNullOrEmpty(currentUserId) && resource.ownerUserId == currentUserId))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}