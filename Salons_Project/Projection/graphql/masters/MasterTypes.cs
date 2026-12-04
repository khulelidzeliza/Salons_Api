using HotChocolate.Data;
using HotChocolate.Data.Filters;
using HotChocolate.Data.Sorting;
using Salons_Project.Domain.Models.Masters;

namespace Salons_Project.Api.Projection.graphql.masters;

public sealed class MasterProfileType : ObjectType<MasterProfile>
{
    protected override void Configure(IObjectTypeDescriptor<MasterProfile> descriptor)
    {
        descriptor.BindFieldsExplicitly();

        descriptor.Field(m => m.Id);
        descriptor.Field(m => m.UserId);
        descriptor.Field(m => m.User);
        descriptor.Field(m => m.Bio);
        descriptor.Field(m => m.YearsOfExperience);
        descriptor.Field(m => m.Specialties);
        descriptor.Field(m => m.InstagramLink);
        descriptor.Field(m => m.IsOpenToWork);
        descriptor.Field(m => m.WorkPlaces);
        descriptor.Field(m => m.Works);
        descriptor.Field(m => m.CreatedAt);
        descriptor.Field(m => m.UpdatedAt);
    }
}

public sealed class MasterWorkPlaceType : ObjectType<MasterWorkPlace>
{
    protected override void Configure(IObjectTypeDescriptor<MasterWorkPlace> descriptor)
    {
        descriptor.BindFieldsExplicitly();

        descriptor.Field(w => w.Id);
        descriptor.Field(w => w.MasterProfileId);
        descriptor.Field(w => w.MasterProfile);
        descriptor.Field(w => w.SalonId);
        descriptor.Field(w => w.SalonName);
        descriptor.Field(w => w.Position);
        descriptor.Field(w => w.StartDate);
        descriptor.Field(w => w.EndDate).IsProjected(true);
        descriptor.Field("isCurrent")
            .Type<NonNullType<BooleanType>>()
            .Resolve(ctx => ctx.Parent<MasterWorkPlace>().EndDate is null);
    }
}

public sealed class MasterWorkType : ObjectType<MasterWork>
{
    protected override void Configure(IObjectTypeDescriptor<MasterWork> descriptor)
    {
        descriptor.BindFieldsExplicitly();

        descriptor.Field(w => w.Id);
        descriptor.Field(w => w.MasterProfileId);
        descriptor.Field(w => w.ProcedureType);
        descriptor.Field(w => w.Pictures);
        descriptor.Field(w => w.SalonId);
        descriptor.Field(w => w.CreatedAt);
    }
}

public sealed class MasterFilterType : FilterInputType<MasterProfile>
{
    protected override void Configure(IFilterInputTypeDescriptor<MasterProfile> descriptor)
    {
        descriptor.BindFieldsExplicitly();
        descriptor.Field(m => m.Id);
        descriptor.Field(m => m.UserId);
        descriptor.Field(m => m.Specialties);        // specialties: { some: { eq: HAIR } }
        descriptor.Field(m => m.IsOpenToWork);
        descriptor.Field(m => m.YearsOfExperience);
    }
}

public sealed class MasterSortType : SortInputType<MasterProfile>
{
    protected override void Configure(ISortInputTypeDescriptor<MasterProfile> descriptor)
    {
        descriptor.BindFieldsExplicitly();
        descriptor.Field(m => m.CreatedAt);
        descriptor.Field(m => m.YearsOfExperience);
    }
}
