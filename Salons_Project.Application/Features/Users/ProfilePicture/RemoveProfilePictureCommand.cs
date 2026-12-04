using MediatR;
using Salons_Project.Domain.Common.Results;

namespace Salons_Project.Application.Features.Users.ProfilePicture;

public record RemoveProfilePictureCommand(int UserId) : IRequest<Result>;
