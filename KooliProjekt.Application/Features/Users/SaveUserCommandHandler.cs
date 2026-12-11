using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommandHandler : IRequestHandler<SaveUserCommand, OperationResult>
    {
        private readonly IUserRepository _userRepository;
        public SaveUserCommandHandler(IUserRepository userRepository) { _userRepository = userRepository; }

        public async Task<OperationResult> Handle(SaveUserCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            User item;
            if (request.Id == 0)
            {
                item = new User();
            }
            else
            {
                item = await _userRepository.GetByIdAsync(request.Id);
                if (item == null) return result.AddPropertyError("Id", "User not found");
            }

            item.username = request.username;
            // Parooli ei hoita kunagi tavatekstina, andmebaasi läheb räsi
            item.password = PasswordHelper.Hash(request.password);
            item.IsAdmin = request.IsAdmin;

            if (request.Id == 0)
            {
                await _userRepository.AddAsync(item);
            }
            else
            {
                await _userRepository.UpdateAsync(item);
            }

            return result;
        }
    }
}
