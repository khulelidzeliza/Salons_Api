using MediatR;
using Microsoft.AspNetCore.Http;
using Salons_Project.Domain.Common.Results;
using Salons_Project.Domain.Enums.Organization;
using Salons_Project.Domain.Enums.User;

namespace Salons_Project.Application.Features.Procedures.UpdateProcedure;

public sealed record UpdateProcedureCommand(
    int UserId,
    int ProcedureId,
    ProcedureType ProcedureType,
    List<string> Masters,
    List<string> KeepFinishedWorks,
    List<IFormFile> NewFinishedWorks,
    Genders Gender = Genders.Other
) : IRequest<Result>;
