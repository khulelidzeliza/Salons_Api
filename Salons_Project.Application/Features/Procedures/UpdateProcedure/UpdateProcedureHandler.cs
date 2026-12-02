using MediatR;
using Microsoft.EntityFrameworkCore;
using Salons_Project.Application.Common.Interfaces;
using Salons_Project.Domain.Common.Results;

namespace Salons_Project.Application.Features.Procedures.UpdateProcedure;

public sealed class UpdateProcedureHandler : IRequestHandler<UpdateProcedureCommand, Result>
{
    private readonly IDataContext _db;

    public UpdateProcedureHandler(IDataContext db) => _db = db;

    public async Task<Result> Handle(UpdateProcedureCommand req, CancellationToken ct)
    {
        var procedure = await _db.Procedures
            .Include(p => p.Salon)
            .FirstOrDefaultAsync(p => p.Id == req.ProcedureId, ct);

        if (procedure is null)
            return Result.Failure(Errors.NotFound("Procedure not found."));

        if (procedure.Salon.UserId != req.UserId)
            return Result.Failure(Errors.Forbidden());

        // One procedure per type per salon
        var typeTaken = await _db.Procedures.AnyAsync(p =>
            p.SalonId == procedure.SalonId &&
            p.Id != procedure.Id &&
            p.ProcedureType == req.ProcedureType, ct);
        if (typeTaken)
            return Result.Failure(Errors.Conflict());

        var current = procedure.FinishedWorks ?? new List<string>();
        var keep = current.Where(path => req.KeepFinishedWorks.Contains(path)).ToList(); // only paths that really belong to this procedure
        var removed = current.Except(keep).ToList();
        var added = await ProcedureFiles.SaveAsync(req.NewFinishedWorks, ct);

        procedure.ProcedureType = req.ProcedureType;
        procedure.Gender = req.Gender;
        procedure.Masters = ProcedureFiles.CleanMasters(req.Masters);
        procedure.FinishedWorks = keep.Concat(added).ToList();

        await _db.SaveChangesAsync(ct);
        ProcedureFiles.Delete(removed);

        return Result.Success();
    }
}
