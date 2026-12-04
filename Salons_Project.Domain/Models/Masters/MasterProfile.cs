using Salons_Project.Domain.Common;
using Salons_Project.Domain.Enums.Organization;
using Salons_Project.Domain.Models.Users;

namespace Salons_Project.Domain.Models.Masters;

public class MasterProfile : BaseEntity
{
    public int UserId { get; set; }
    public User User{ get; set; }
    
    public string? Bio { get; set; }
    public int YearsOfExperience { get; set; }

    public List<ProcedureType> Specialties { get; set; } = new();
    public string? InstagramLink { get; set; }
    public bool IsOpenToWork { get; set; }
    public List<MasterWorkPlace> WorkPlaces  { get; set; } = new();
    public List<MasterWork> Works  { get; set; } = new();
    
    
}