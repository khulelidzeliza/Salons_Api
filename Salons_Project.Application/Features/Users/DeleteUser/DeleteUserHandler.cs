using MediatR;
using Microsoft.EntityFrameworkCore;
using Salons_Project.Application.Common.Interfaces;
using Salons_Project.Domain.Common.Results;

namespace Salons_Project.Application.Features.Users.DeleteUser;
    public class DeleteUserHandler : IRequestHandler<DeleteUserCommand , Result>
    {
        private readonly IDataContext _db;
        public DeleteUserHandler(IDataContext db) => _db = db;
       
        public async Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Id == request.userId, cancellationToken);

            if (user is null)
                return Result.Failure(Errors.DoesNotExist()); 

            // Reviews and favorites point at the user without cascade delete, so remove them first
            _db.Reviews.RemoveRange(_db.Reviews.Where(r => r.UserId == user.Id));
            _db.Favorites.RemoveRange(_db.Favorites.Where(f => f.UserId == user.Id));

            // Masters' history / portfolio keep the salon's name but lose the link
            foreach (var w in _db.MasterWorkplaces.Where(x => x.Salon != null && x.Salon.UserId == user.Id))
                w.SalonId = null;
            foreach (var w in _db.MasterWorks.Where(x => x.Salon != null && x.Salon.UserId == user.Id))
                w.SalonId = null;

            _db.Users.Remove(user);
            await _db.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }

