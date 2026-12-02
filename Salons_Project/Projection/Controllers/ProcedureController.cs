using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Salons_Project.Api.Extensions.Auth;
using Salons_Project.Application.Features.Procedures.DeleteProcedure;
using Salons_Project.Application.Features.Procedures.UpdateProcedure;
using Salons_Project.Application.Features.Salons.AddProcedures;

namespace Salons_Project.Api.Projection.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProcedureController : Controller
{
    private readonly IMediator _mediator;
    public ProcedureController(IMediator mediator) => _mediator = mediator;

    [HttpPost("add-procedure")]
    public async Task<IActionResult> AddProcedure([FromForm] AddProcedureRequest req, CancellationToken ct)
    {
        // userid always comes from the token, never from the form
        var cmd = new AddProcedureCommand(
            this.GetUserId(),
            req.SalonId,
            req.ProcedureType,
            req.Masters,
            req.FinishedWorks,
            req.Gender
        );

        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpPut("update-procedure")]
    public async Task<IActionResult> UpdateProcedure([FromForm] UpdateProcedureRequest req, CancellationToken ct)
    {
        var cmd = new UpdateProcedureCommand(
            this.GetUserId(),
            req.ProcedureId,
            req.ProcedureType,
            req.Masters ?? new(),
            req.KeepFinishedWorks ?? new(),
            req.NewFinishedWorks ?? new(),
            req.Gender
        );

        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    // FIX: the old "delete-procedure" sent a DeleteSalonCommand and deleted the whole salon
    [HttpDelete("delete-procedure/{id:int}")]
    public async Task<IActionResult> DeleteProcedure(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeleteProcedureCommand(this.GetUserId(), id), ct);
        return Ok(result);
    }
}
