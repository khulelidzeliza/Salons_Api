using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Salons_Project.Api.Extensions.Auth;
using Salons_Project.Application.Features.Review.CreateReview;
using Salons_Project.Application.Features.Review.DeleteReview;

namespace Salons_Project.Api.Projection.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ReviewsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReviewsController(IMediator mediator) => _mediator = mediator;

    [HttpPost("create-review")]
    public async Task<IActionResult> CreateReview(CreateReviewRequest req, CancellationToken ct)
    {
        var cmd = new CreateReviewCommand(this.GetUserId(), req.SalonId, req.Star, req.Comment);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpDelete("delete-review/{id:int}")]
    public async Task<IActionResult> DeleteReview(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeleteReviewCommand(this.GetUserId(), id), ct);
        return Ok(result);
    }
}
