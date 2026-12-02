using Microsoft.AspNetCore.Http;
using Salons_Project.Domain.Enums.Organization;
using Salons_Project.Domain.Enums.User;


namespace Salons_Project.Application.Features.Salons.AddProcedures;

public class AddProcedureRequest
{
    public int userid { get; set; }
    public ProcedureType ProcedureType { get; set; } = ProcedureType.Hair;
    /// <summary>Who the procedure is for: Female, Male or Other (= everyone)</summary>
    public Genders Gender { get; set; } = Genders.Other;
    public List<string> Masters { get; set; }
    public List<IFormFile> FinishedWorks { get; set; }
    public int SalonId { get; set; }
}
