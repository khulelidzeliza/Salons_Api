using Salons_Project.Domain.Common;
using Salons_Project.Domain.Enums.Organization;
using Salons_Project.Domain.Models.Organization;

namespace Salons_Project.Domain.Models.Masters;

public class MasterWork : BaseEntity
{
    public int MasterProfileId { get; set; }
    public MasterProfile MasterProfile { get; set; }
    
    public ProcedureType ProcedureType  { get; set; }
    public List<string> Pictures { get; set; } = new();
    public int? SalonId { get; set; }
    public Salon Salon { get; set; }
    
}