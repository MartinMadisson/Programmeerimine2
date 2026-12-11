using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Players
{
    public class SavePlayerCommandHandler : IRequestHandler<SavePlayerCommand, OperationResult>
    {
        private readonly IPlayerRepository _playerRepository;
        public SavePlayerCommandHandler(IPlayerRepository playerRepository) { _playerRepository = playerRepository; }

        public async Task<OperationResult> Handle(SavePlayerCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            Player item;
            if (request.Id == 0)
            {
                item = new Player();
            }
            else
            {
                item = await _playerRepository.GetByIdAsync(request.Id);
                if (item == null) return result.AddPropertyError("Id", "Player not found");
            }

            item.Name = request.Name;

            if (request.Id == 0)
            {
                await _playerRepository.AddAsync(item);
            }
            else
            {
                await _playerRepository.UpdateAsync(item);
            }

            return result;
        }
    }
}
