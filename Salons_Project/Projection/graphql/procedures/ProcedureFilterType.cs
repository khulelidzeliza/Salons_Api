using HotChocolate.Data.Filters;
using Salons_Project.Domain.Models.Organization;

namespace Salons_Project.Api.Projection.graphql.procedures;

public class ProcedureFilterType : FilterInputType<Procedure>
{
    protected override void Configure(IFilterInputTypeDescriptor<Procedure> descriptor)
    {
        descriptor.BindFieldsExplicitly();

        descriptor.Field(p => p.ProcedureType);
        descriptor.Field(p => p.Gender);  
        descriptor.Field(s => s.Masters);
        descriptor.Field(s => s.FinishedWorks);
    }
}