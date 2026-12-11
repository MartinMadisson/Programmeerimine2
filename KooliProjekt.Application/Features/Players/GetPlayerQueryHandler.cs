using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Players
{
    public class GetPlayerQueryHandler : IRequestHandler<GetPlayerQuery, OperationResult<PlayerDto>>
    {
        private readonly IPlayerRepository _playerRepository;
        public GetPlayerQueryHandler(IPlayerRepository playerRepository) { _playerRepository = playerRepository; }

        public async Task<OperationResult<PlayerDto>> Handle(GetPlayerQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PlayerDto>();

            var player = await _playerRepository.GetByIdAsync(request.Id);
            if (player == null)
            {
                return result;
            }

            result.Value = new PlayerDto
            {
                Id = player.Id,
                Name = player.Name
            };

            return result;
        }
    }
}
