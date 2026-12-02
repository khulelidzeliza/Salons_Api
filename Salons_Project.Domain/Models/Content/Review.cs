using Salons_Project.Domain.Common;
using Salons_Project.Domain.Enums.Content;
using Salons_Project.Domain.Models.Organization;
using Salons_Project.Domain.Models.Users;

namespace Salons_Project.Domain.Models.Content;

public class Review : BaseEntity
{
    public Star star { get; set; } = Star.Three;
    public string? Comment { get; set; }

    public int SalonId { get; set; }
    public Salon Salon { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    /// <summary>
    /// Name shown on the salon page. Copied from the user when the review is written,
    /// so the public reviews never need to expose the user (and their email).
    /// </summary>
    public string AuthorName { get; set; } = string.Empty;
}
