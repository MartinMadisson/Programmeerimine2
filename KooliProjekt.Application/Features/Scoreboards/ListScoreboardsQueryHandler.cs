using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
namespace KooliProjekt.Application.Features.Scoreboards
{
    public class ListScoreboardsQueryHandler : IRequestHandler<ListScoreboardsQuery, OperationResult<PagedResult<ScoreboardItemDto>>>
    {
        private readonly IScoreboardRepository _scoreboardRepository;
        public ListScoreboardsQueryHandler(IScoreboardRepository scoreboardRepository) { _scoreboardRepository = scoreboardRepository; }
        public async Task<OperationResult<PagedResult<ScoreboardItemDto>>> Handle(ListScoreboardsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<ScoreboardItemDto>>();
            var scoreboards = await _scoreboardRepository.ListAsync(request.Page, request.PageSize);

            result.Value = new PagedResult<ScoreboardItemDto>
            {
                CurrentPage = scoreboards.CurrentPage,
                PageCount = scoreboards.PageCount,
                PageSize = scoreboards.PageSize,
                RowCount = scoreboards.RowCount,
                Results = scoreboards.Results.Select(scoreboard => new ScoreboardItemDto
                {
                    Id = scoreboard.Id,
                    TournamentId = scoreboard.TournamentId,
                    UserId = scoreboard.UserId,
                    Score = scoreboard.Score
                }).ToList()
            };
            return result;
        }
    }
}
