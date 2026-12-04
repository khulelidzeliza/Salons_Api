using Salons_Project.Domain.Models.Content;
using Salons_Project.Domain.Models.Users;

namespace Salons_Project.Api.Projection.graphql.users;

public sealed class UserType : ObjectType<User>
{
    protected override void Configure(IObjectTypeDescriptor<User> descriptor)
    {
        // Always loaded: the private fields below compare it with the signed-in user
        descriptor.Field(e => e.Id).IsProjected(true);

        // ── Public ──
        descriptor.Field(e => e.Role);
        descriptor.Field(e => e.UserName);
        descriptor.Field(e => e.Gender);
        descriptor.Field(e => e.City);
        descriptor.Field(e => e.ProfilePicture);
        descriptor.Field(e => e.Salons);
        descriptor.Field(e => e.MasterProfile);

        // ── Private: real value only for the user themself (and admins), others get null / [] ──
        descriptor
            .Field(e => e.Email)
            .Type<StringType>()
            .Resolve(e => e.Parent<User>().Email.Value)
            .OnlyForSelf();
        descriptor.Field(e => e.PhoneNumber).OnlyForSelf();
        descriptor.Field(e => e.Age).Type<IntType>().OnlyForSelf();
        descriptor.Field(e => e.IsVerified).Type<BooleanType>().OnlyForSelf();
        descriptor.Field(e => e.Favorites).OnlyForSelf(Array.Empty<Favorite>());
        descriptor.Field(e => e.FavoritedSalons).OnlyForSelf(Array.Empty<int>());

        descriptor.Ignore(e => e.Password);
        descriptor.Ignore(e => e.EmailVerification);
        descriptor.Ignore(e => e.PasswordEmailVerification);
    }
}


