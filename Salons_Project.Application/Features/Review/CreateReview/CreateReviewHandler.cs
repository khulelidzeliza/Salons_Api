using MediatR;
using Microsoft.EntityFrameworkCore;
using Salons_Project.Application.Common.Interfaces;
using Salons_Project.Domain.Common.Results;
using Salons_Project.Domain.Enums.Content;
using ReviewEntity = Salons_Project.Domain.Models.Content.Review;

namespace Salons_Project.Application.Features.Review.CreateReview;

public sealed class CreateReviewHandler : IRequestHandler<CreateReviewCommand, Result>
{
    private readonly IDataContext _db;

    public CreateReviewHandler(IDataContext db) => _db = db;

    public async Task<Result> Handle(CreateReviewCommand req, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == req.UserId, ct);
        if (user is null)
            return Result.Failure(Errors.NotFound("User not found"));

        var salon = await _db.Salons.FirstOrDefaultAsync(s => s.Id == req.SalonId, ct);
        if (salon is null)
            return Result.Failure(Errors.NotFound("Salon not found"));

        // Owners can't rate their own salon
        if (salon.UserId == req.UserId)
            return Result.Failure(Errors.Forbidden());

        var star = (Star)(req.Star - 1);                       // 1..5 → One..Five
        var comment = string.IsNullOrWhiteSpace(req.Comment) ? null : req.Comment.Trim();

        var existing = await _db.Reviews
            .FirstOrDefaultAsync(r => r.SalonId == req.SalonId && r.UserId == req.UserId, ct);

        if (existing is not null)
        {
            existing.star = star;
            existing.Comment = comment;
            existing.AuthorName = user.UserName;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            _db.Reviews.Add(new ReviewEntity
            {
                SalonId = req.SalonId,
                UserId = req.UserId,
                star = star,
                Comment = comment,
                AuthorName = user.UserName,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            });
        }

        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
