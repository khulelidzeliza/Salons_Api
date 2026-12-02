namespace Salons_Project.Application.Features.Review.CreateReview;

public class CreateReviewRequest
{
    public int SalonId { get; set; }
    /// <summary>1 to 5</summary>
    public int Star { get; set; }
    public string? Comment { get; set; }
}
