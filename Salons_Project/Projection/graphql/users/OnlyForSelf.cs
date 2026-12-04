using System.Security.Claims;
using Salons_Project.Domain.Enums.User;
using Salons_Project.Domain.Models.Users;

namespace Salons_Project.Api.Projection.graphql.users;


public static class OnlyForSelfExtensions
{
   
    public static IObjectFieldDescriptor OnlyForSelf(this IObjectFieldDescriptor field, object? hidden = null) =>
        field.Use(next => async ctx =>
        {
            await next(ctx);

            var principal = ctx.Services.GetRequiredService<IHttpContextAccessor>().HttpContext?.User;
            var me = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var owner = ctx.Parent<User>();

            var allowed = principal?.IsInRole(nameof(Roles.Admin)) == true
                          || (me is not null && owner is not null && me == owner.Id.ToString());

            if (!allowed)
                ctx.Result = hidden;
        });
}
