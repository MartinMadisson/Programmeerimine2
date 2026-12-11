using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
namespace KooliProjekt.Application.Features.Players
{
    public class ListPlayersQueryHandler : IRequestHandler<ListPlayersQuery, OperationResult<PagedResult<PlayerItemDto>>>
    {
        private readonly IPlayerRepository _playerRepository;
        public ListPlayersQueryHandler(IPlayerRepository playerRepository) { _playerRepository = playerRepository; }
        public async Task<OperationResult<PagedResult<PlayerItemDto>>> Handle(ListPlayersQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PlayerItemDto>>();
            var players = await _playerRepository.ListAsync(request.Page, request.PageSize);

            result.Value = new PagedResult<PlayerItemDto>
            {
                CurrentPage = players.CurrentPage,
                PageCount = players.PageCount,
                PageSize = players.PageSize,
                RowCount = players.RowCount,
                Results = players.Results.Select(player => new PlayerItemDto
                {
                    Id = player.Id,
                    Name = player.Name
                }).ToList()
            };
            return result;
        }
    }
}
