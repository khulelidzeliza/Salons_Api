using MediatR;
using Salons_Project.Domain.Common.Results;

namespace Salons_Project.Application.Features.Review.CreateReview;

/// <summary>Writes the user's review of a salon, or updates it if they already wrote one.</summary>
public record CreateReviewCommand(
    int UserId,
    int SalonId,
    int Star,
    string? Comment
) : IRequest<Result>;
