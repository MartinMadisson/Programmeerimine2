using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, OperationResult<int?>>
    {
        private readonly IUserRepository _userRepository;

        public RegisterCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult<int?>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var name = request.Username.Trim();
            if (await _userRepository.IsUsernameTakenAsync(name))
            {
                return result.AddPropertyError("Username", "This username is already taken.");
            }

            var user = new User
            {
                username = name,
                password = PasswordHelper.Hash(request.Password),
                IsAdmin = false   // registreerija ei saa ennast adminiks teha
            };

            await _userRepository.AddAsync(user);

            result.Value = user.id;
            return result;
        }
    }
}
