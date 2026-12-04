
using Salons_Project.Domain.Common;
using Salons_Project.Domain.Enums.Organization;
using Salons_Project.Domain.Enums.User;

namespace Salons_Project.Domain.Models.Organization;

public class Procedure : BaseEntity
{
    public ProcedureType ProcedureType { get; set; } = ProcedureType.Hair;
    public Genders Gender { get; set; } = Genders.Other;
    public List<string> Masters { get; set; } = new();
    public List<string> FinishedWorks { get; set; } = new();
    public Salon Salon { get; set; }
    public int SalonId { get; set; }

}
