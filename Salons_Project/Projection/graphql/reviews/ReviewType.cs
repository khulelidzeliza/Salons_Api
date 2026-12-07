using Salons_Project.Domain.Models.Content;

namespace Salons_Project.Api.Projection.graphql.reviews;

public sealed class ReviewType : ObjectType<Review>
{
    protected override void Configure(IObjectTypeDescriptor<Review> descriptor)
    {
        descriptor.BindFieldsExplicitly();

        descriptor.Field(r => r.Id);
        descriptor.Field(r => r.star);
        descriptor.Field(r => r.Comment);
        descriptor.Field(r => r.AuthorName);
        descriptor.Field(r => r.UserId);
        descriptor.Field(r => r.SalonId);
        descriptor.Field(r => r.CreatedAt);
        descriptor.Field(r => r.UpdatedAt);
    }
}