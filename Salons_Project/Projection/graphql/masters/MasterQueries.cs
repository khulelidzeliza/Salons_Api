using HotChocolate.CostAnalysis.Types;
using MediatR;
using Salons_Project.Application.Features.Masters.Queries;
using Salons_Project.Domain.Models.Masters;

namespace Salons_Project.Api.Projection.graphql.masters;

[QueryType]
public sealed class MasterQueries
{
    [UseProjection]
    [UseFiltering(typeof(MasterFilterType))]
    [UseSorting(typeof(MasterSortType))]
    [ListSize(AssumedSize = 50)]
    public Task<IQueryable<MasterProfile>> getMasters(IMediator mediator, CancellationToken ct) =>
        mediator.Send(new GetMastersQueryable(), ct);

    [UseProjection]
    public Task<IQueryable<MasterProfile>> getMasterById(int id, IMediator mediator, CancellationToken ct) =>
        mediator.Send(new GetMasterByIdQueryable(id), ct);
}