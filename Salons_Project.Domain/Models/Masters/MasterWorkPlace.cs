using Salons_Project.Domain.Common;
using Salons_Project.Domain.Models.Organization;

namespace Salons_Project.Domain.Models.Masters;

public class MasterWorkPlace : BaseEntity
{
    public int MasterProfileId { get; set; }
    public MasterProfile MasterProfile { get; set; }
    public string SalonName { get; set; } = string.Empty;

    public int? SalonId { get; set; }
    public Salon Salon { get; set; }
    public string? Position { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    public bool IsCurrent => EndDate is null;
}