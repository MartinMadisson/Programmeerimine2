using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeUsernameCommandHandler : IRequestHandler<ChangeUsernameCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public ChangeUsernameCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(ChangeUsernameCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var userId = _userProvider.UserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }
            var myId = userId.Value;

            var user = await _dbContext.Users
                .Where(u => u.id == myId)
                .FirstOrDefaultAsync(cancellationToken);
            if (user == null)
            {
                return result.AddError("User not found");
            }

            var newName = request.NewUsername.Trim();
            var taken = await _dbContext.Users
                .AnyAsync(u => u.id != myId && u.username.ToLower() == newName.ToLower(), cancellationToken);
            if (taken)
            {
                return result.AddPropertyError("NewUsername", "This username is already taken.");
            }

            user.username = newName;
            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
