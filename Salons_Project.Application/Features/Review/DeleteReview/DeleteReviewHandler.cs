using MediatR;
using Microsoft.EntityFrameworkCore;
using Salons_Project.Application.Common.Interfaces;
using Salons_Project.Domain.Common.Results;

namespace Salons_Project.Application.Features.Review.DeleteReview;

public sealed class DeleteReviewHandler : IRequestHandler<DeleteReviewCommand, Result>
{
    private readonly IDataContext _db;

    public DeleteReviewHandler(IDataContext db) => _db = db;

    public async Task<Result> Handle(DeleteReviewCommand req, CancellationToken ct)
    {
        var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == req.ReviewId, ct);
        if (review is null)
            return Result.Failure(Errors.NotFound("Review not found"));

        if (review.UserId != req.UserId)
            return Result.Failure(Errors.Forbidden());

        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }
}