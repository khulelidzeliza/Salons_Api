using MediatR;
using Salons_Project.Domain.Common.Results;

namespace Salons_Project.Application.Features.Review.DeleteReview;

public record DeleteReviewCommand(int UserId, int ReviewId) : IRequest<Result>;