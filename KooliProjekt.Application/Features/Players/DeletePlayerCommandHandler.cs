using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Players
{
    public class DeletePlayerCommandHandler : IRequestHandler<DeletePlayerCommand, OperationResult>
    {
        private readonly IPlayerRepository _playerRepository;
        public DeletePlayerCommandHandler(IPlayerRepository playerRepository) { _playerRepository = playerRepository; }

        public async Task<OperationResult> Handle(DeletePlayerCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = await _playerRepository.GetByIdAsync(request.Id);
            if (item == null) return result.AddPropertyError("Id", "Player not found");

            await _playerRepository.DeleteAsync(request.Id);
            return result;
        }
    }
}
