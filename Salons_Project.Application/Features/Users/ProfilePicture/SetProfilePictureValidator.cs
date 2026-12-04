using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Salons_Project.Domain.Common.Results;

namespace Salons_Project.Application.Features.Users.ProfilePicture;

public class SetProfilePictureValidator : AbstractValidator<SetProfilePictureCommand>
{
    private static readonly string[] ImageTypes = { "image/jpeg", "image/png", "image/webp" };

    public SetProfilePictureValidator()
    {
        RuleFor(x => x.File).NotNull().WithMessage("Choose a photo");
        RuleFor(x => x.File.ContentType)
            .Must(t => ImageTypes.Contains(t)).When(x => x.File is not null)
            .WithMessage("Only JPG, PNG or WebP photos");
        RuleFor(x => x.File.Length)
            .InclusiveBetween(1, 5 * 1024 * 1024).When(x => x.File is not null)
            .WithMessage("The photo must be under 5 MB");
    }
}