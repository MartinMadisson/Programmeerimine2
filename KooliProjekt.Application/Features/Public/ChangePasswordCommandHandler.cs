using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, OperationResult>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserProvider _userProvider;

        public ChangePasswordCommandHandler(IUserRepository userRepository, IUserProvider userProvider)
        {
            _userRepository = userRepository;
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

            var user = await _userRepository.GetByIdAsync(myId);
            if (user == null)
            {
                return result.AddError("User not found");
            }

            if (!PasswordHelper.Verify(request.CurrentPassword, user.password))
            {
                return result.AddPropertyError("CurrentPassword", "Current password is incorrect.");
            }

            if (string.Equals(request.NewPassword.Trim(), user.username, StringComparison.OrdinalIgnoreCase))
            {
                return result.AddPropertyError("NewPassword", "Password must not be the same as the username.");
            }

            user.password = PasswordHelper.Hash(request.NewPassword);
            await _userRepository.UpdateAsync(user);

            return result;
        }
    }
}
