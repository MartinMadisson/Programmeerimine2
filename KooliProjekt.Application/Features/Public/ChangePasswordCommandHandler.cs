using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public ChangePasswordCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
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

            if (!PasswordHelper.Verify(request.CurrentPassword, user.password))
            {
                return result.AddPropertyError("CurrentPassword", "Current password is incorrect.");
            }

            if (string.Equals(request.NewPassword.Trim(), user.username, System.StringComparison.OrdinalIgnoreCase))
            {
                return result.AddPropertyError("NewPassword", "Password must not be the same as the username.");
            }

            user.password = PasswordHelper.Hash(request.NewPassword);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
