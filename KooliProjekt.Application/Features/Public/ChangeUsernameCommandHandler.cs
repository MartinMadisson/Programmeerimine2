using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeUsernameCommandHandler : IRequestHandler<ChangeUsernameCommand, OperationResult>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserProvider _userProvider;

        public ChangeUsernameCommandHandler(IUserRepository userRepository, IUserProvider userProvider)
        {
            _userRepository = userRepository;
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

            var user = await _userRepository.GetByIdAsync(myId);
            if (user == null)
            {
                return result.AddError("User not found");
            }

            var newName = request.NewUsername.Trim();
            if (await _userRepository.IsUsernameTakenAsync(newName, myId))
            {
                return result.AddPropertyError("NewUsername", "This username is already taken.");
            }

            user.username = newName;
            await _userRepository.UpdateAsync(user);

            return result;
        }
    }
}
