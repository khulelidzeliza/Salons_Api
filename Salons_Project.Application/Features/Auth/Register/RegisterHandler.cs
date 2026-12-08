using MediatR;
using Salons_Project.Application.Common.Interfaces;
using Salons_Project.Application.Features.Auth.Service;
using Salons_Project.Domain.Common.Results;
using Salons_Project.Domain.Models.Users;
using Microsoft.EntityFrameworkCore;
using Salons_Project.Application.Common.Options;

namespace Salons_Project.Application.Features.Auth.Register;


public class RegisterHandler : IRequestHandler<RegisterCommand, Result>
{
    private readonly IDataContext _db;
    private readonly IAuthEmailService _email;
    private readonly AuthOptions _auth;

    public RegisterHandler(IDataContext db, IAuthEmailService email, AuthOptions auth)
    {
        _db = db;
        _email = email;
        _auth = auth;
    }
    public async Task<Result> Handle(RegisterCommand req, CancellationToken ct)
    {
        var emailTaken = await _db.Users
            .AnyAsync(u => u.Email.Value == req.Email, ct);

        if (emailTaken)
            return Result.Failure(Errors.AlreadyExists());
        var userResult = User.Create(req.Username, req.Email , req.Role);
        if (!userResult.IsSuccess) return Result.Failure(userResult.Error!);

        var user = userResult.Value!;
        user.SetPassword(BCrypt.Net.BCrypt.HashPassword(req.Password));

        // Test servers that can't send e-mail: verify the account right away
        if (_auth.AutoVerifyEmail)
        {
            user.Verify();
            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);
            return Result.Success();
        }

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        var verification = await _email.SendEmailVerification(user);

        verification.SetUserId(user.Id);

        _db.EmailVerifications.Add(verification);
        await _db.SaveChangesAsync(ct);

        user.SetEmailVerification(verification);

        return Result.Success();
    }


}