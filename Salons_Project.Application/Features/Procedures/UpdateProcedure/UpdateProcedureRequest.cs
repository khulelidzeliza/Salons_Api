using Microsoft.AspNetCore.Http;
using Salons_Project.Domain.Enums.Organization;
using Salons_Project.Domain.Enums.User;

namespace Salons_Project.Application.Features.Procedures.UpdateProcedure;

public class UpdateProcedureRequest
{
    public int ProcedureId { get; set; }
    public ProcedureType ProcedureType { get; set; }
    /// <summary>Who the procedure is for: Female, Male or Other (= everyone)</summary>
    public Genders Gender { get; set; } = Genders.Other;
    public List<string> Masters { get; set; } = new();
    /// <summary>Existing photo paths to keep. Anything not listed is removed.</summary>
    public List<string> KeepFinishedWorks { get; set; } = new();
    public List<IFormFile> NewFinishedWorks { get; set; } = new();
}
