using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Salons_Project.Api.Extensions.Auth;
using Salons_Project.Application.Features.Users.DeleteUser;
using Salons_Project.Application.Features.Users.ProfilePicture;
using Salons_Project.Application.Features.Users.UpdateUser;

namespace Salons_Project.Api.Projection.Controllers;

[Route("api/[controller]")]
[ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UsersController(IMediator mediator) => _mediator = mediator;

        [HttpDelete("delete-user")]
        public async Task<IActionResult> DeleteUser(CancellationToken ct)
        {
            var userId = this.GetUserId();

            var result = await _mediator.Send(new DeleteUserCommand(userId), ct);
            return result.IsSuccess ? NoContent() : NotFound(result);
        }

        [HttpPatch("update-user")]
        public async Task<IActionResult> UpdateUser(UpdateUserRequest req, CancellationToken ct)
        {
            var userId = this.GetUserId();

            var cmd = new UpdateUserCommand(userId, req.Age, req.UserName, req.PhoneNumber, req.City);

            var result = await _mediator.Send(cmd, ct);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [Authorize]
        [HttpPost("profile-picture")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> SetProfilePicture(IFormFile file, CancellationToken ct) =>
            Ok(await _mediator.Send(new SetProfilePictureCommand(this.GetUserId(), file), ct));

        [Authorize]
        [HttpDelete("profile-picture")]
        public async Task<IActionResult> RemoveProfilePicture(CancellationToken ct) =>
            Ok(await _mediator.Send(new RemoveProfilePictureCommand(this.GetUserId()), ct));
    }

