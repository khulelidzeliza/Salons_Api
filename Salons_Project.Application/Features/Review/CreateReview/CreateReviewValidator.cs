using FluentValidation;

namespace Salons_Project.Application.Features.Review.CreateReview;

public class CreateReviewValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewValidator()
    {
        RuleFor(x => x.SalonId).GreaterThan(0);
        RuleFor(x => x.Star).InclusiveBetween(1, 5);
        RuleFor(x => x.Comment).MaximumLength(1000);
    }
}
