using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Salons_Project.Application.Common.Interfaces;
using Salons_Project.Application.Features.Upload_Picture;
using Salons_Project.Domain.Common.Results;

namespace Salons_Project.Application.Features.Users.ProfilePicture;

public sealed class SetProfilePictureHandler : IRequestHandler<SetProfilePictureCommand, Result<string>>
{
    private readonly IDataContext _db;
    private readonly IUploadService _files;
    public SetProfilePictureHandler(IDataContext db, IUploadService files) { _db = db; _files = files; }

    public async Task<Result<string>> Handle(SetProfilePictureCommand req, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == req.UserId, ct);
        if (user is null)
            return Result<string>.Failure(Errors.NotFound("User not found"));

        var uploaded = await _files.UploadAsync(new List<IFormFile> { req.File }, "users", ct);
        if (uploaded.Count == 0)
            return Result<string>.Failure(Errors.Invalid("The photo is empty"));

        var old = user.ProfilePicture;
        user.ProfilePicture = uploaded[0];
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        if (old is not null) _files.Delete(new[] { old });
        return Result<string>.Success(uploaded[0]);
    }
}