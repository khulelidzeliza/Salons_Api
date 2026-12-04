using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Salons_Project.Api.Extensions.Auth;
using Salons_Project.Application.Features.Masters.BecomeMaster;
using Salons_Project.Application.Features.Masters.UpdateMasterProfile;
using Salons_Project.Application.Features.Masters.WorkPlaces;
using Salons_Project.Application.Features.Masters.Works;

namespace Salons_Project.Api.Projection.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]

public class MastersController : Controller
{
    private readonly IMediator _mediator;
    public MastersController(IMediator mediator) => _mediator = mediator;

    [HttpPost("become-master")]
    public async Task<IActionResult> BecomeMaster(CancellationToken ct) =>
        Ok(await _mediator.Send(new BecomeMasterCommand(this.GetUserId()), ct));

    [HttpPut("update-profile")]
    public async Task<IActionResult> UpdateProfile(UpdateMasterProfileRequest req, CancellationToken ct)
    {
        var cmd = new UpdateMasterProfileCommand(
            this.GetUserId(), req.Bio, req.YearsOfExperience,
            req.Specialties ?? new(), req.InstagramLink, req.IsOpenToWork);
        return Ok(await _mediator.Send(cmd, ct));
    }


    [HttpPost("add-workplace")]
    public async Task<IActionResult> AddWorkPlace(WorkPlaceRequest req, CancellationToken ct) =>
        Ok(await _mediator.Send(new SaveWorkPlaceCommand(
            this.GetUserId(), null, req.SalonId, req.SalonName, req.Position, req.StartDate, req.EndDate), ct));

    [HttpPut("update-workplace/{id:int}")]
    public async Task<IActionResult> UpdateWorkPlace(int id, WorkPlaceRequest req, CancellationToken ct) =>
        Ok(await _mediator.Send(new SaveWorkPlaceCommand(
            this.GetUserId(), id, req.SalonId, req.SalonName, req.Position, req.StartDate, req.EndDate), ct));

    [HttpDelete("delete-workplace/{id:int}")]
    public async Task<IActionResult> DeleteWorkPlace(int id, CancellationToken ct) =>
        Ok(await _mediator.Send(new DeleteWorkPlaceCommand(this.GetUserId(), id), ct));

    [HttpPost("add-work")]
    [RequestSizeLimit(110 * 1024 * 1024)]
    public async Task<IActionResult> AddWork([FromForm] AddWorkRequest req, CancellationToken ct) =>
        Ok(await _mediator.Send(new AddWorkCommand(
            this.GetUserId(), req.ProcedureType, req.SalonId, req.Pictures ?? new()), ct));

    [HttpDelete("delete-work/{id:int}")]
    public async Task<IActionResult> DeleteWork(int id, CancellationToken ct) =>
        Ok(await _mediator.Send(new DeleteWorkCommand(this.GetUserId(), id), ct));
}
