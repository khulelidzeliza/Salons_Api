using MediatR;
using Microsoft.EntityFrameworkCore;
using Salons_Project.Application.Common.Interfaces;
using Salons_Project.Application.Features.Procedures;
using Salons_Project.Domain.Common.Results;
using Salons_Project.Domain.Models.Organization;

namespace Salons_Project.Application.Features.Salons.AddProcedures;

public sealed class AddProcedureHandler : IRequestHandler<AddProcedureCommand, Result>
{
    private readonly IDataContext _db;

    public AddProcedureHandler(IDataContext db) => _db = db;

    public async Task<Result> Handle(AddProcedureCommand req, CancellationToken ct)
    {
        var salon = await _db.Salons.FirstOrDefaultAsync(s => s.Id == req.SalonId, ct);
        if (salon is null)
            return Result.Failure(Errors.NotFound("Salon not found."));

        // Only the owner can add procedures to a salon
        if (salon.UserId != req.userid)
            return Result.Failure(Errors.Forbidden());

        var procedure = new Procedure
        {
            ProcedureType = req.ProcedureType,
            Gender = req.Gender,
            Masters = ProcedureFiles.CleanMasters(req.Masters),
            FinishedWorks = await ProcedureFiles.SaveAsync(req.FinishedWorks, ct),
            SalonId = req.SalonId,
        };

        _db.Procedures.Add(procedure);
        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}
