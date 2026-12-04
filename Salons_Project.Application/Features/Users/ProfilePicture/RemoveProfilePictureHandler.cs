using MediatR;
using Microsoft.EntityFrameworkCore;
using Salons_Project.Application.Common.Interfaces;
using Salons_Project.Application.Features.Upload_Picture;
using Salons_Project.Domain.Common.Results;

namespace Salons_Project.Application.Features.Users.ProfilePicture;

public sealed class RemoveProfilePictureHandler : IRequestHandler<RemoveProfilePictureCommand, Result>
{
    private readonly IDataContext _db;
    private readonly IUploadService _files;
    public RemoveProfilePictureHandler(IDataContext db, IUploadService files) { _db = db; _files = files; }

    public async Task<Result> Handle(RemoveProfilePictureCommand req, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == req.UserId, ct);
        if (user is null)
            return Result.Failure(Errors.NotFound("User not found"));

        var old = user.ProfilePicture;
        user.ProfilePicture = null;
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        if (old is not null) _files.Delete(new[] { old });
        return Result.Success();
    }
}
