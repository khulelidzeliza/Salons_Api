using MediatR;
using Microsoft.AspNetCore.Http;
using Salons_Project.Domain.Common.Results;

namespace Salons_Project.Application.Features.Users.ProfilePicture;

public record SetProfilePictureCommand(int UserId, IFormFile File) : IRequest<Result<string>>;
