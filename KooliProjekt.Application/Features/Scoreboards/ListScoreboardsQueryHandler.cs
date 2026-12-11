using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Features.Scoreboards
{
    public class ListScoreboardsQueryHandler : IRequestHandler<ListScoreboardsQuery, OperationResult<PagedResult<ScoreboardItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        public ListScoreboardsQueryHandler(ApplicationDbContext dbContext) { _dbContext = dbContext; }
        public async Task<OperationResult<PagedResult<ScoreboardItemDto>>> Handle(ListScoreboardsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<ScoreboardItemDto>>();
            result.Value = PagedResult<ScoreboardItemDto>.Empty(request.PageSize);

            if (request.TournamentId <= 0 || request.UserId <= 0)
            {
                return result;
            }

            if (request.ScoreFrom > request.ScoreTo)
            {
                return result;
            }

            if (request.HasScore == false && request.ScoreFrom > 0)
            {
                return result;
            }

            if (request.HasScore == true && request.ScoreTo <= 0)
            {
                return result;
            }

            var query = _dbContext.Scoreboards.AsQueryable();

            if (request.TournamentId.HasValue)
            {
                var tournamentId = request.TournamentId.Value;
                query = query.Where(x => x.TournamentId == tournamentId);
            }

            if (request.UserId.HasValue)
            {
                var userId = request.UserId.Value;
                query = query.Where(x => x.UserId == userId);
            }

            if (request.ScoreFrom.HasValue)
            {
                var scoreFrom = request.ScoreFrom.Value;
                query = query.Where(x => x.Score >= scoreFrom);
            }

            if (request.ScoreTo.HasValue)
            {
                var scoreTo = request.ScoreTo.Value;
                query = query.Where(x => x.Score <= scoreTo);
            }

            if (request.HasScore.HasValue)
            {
                if (request.HasScore.Value)
                {
                    query = query.Where(x => x.Score > 0);
                }
                else
                {
                    query = query.Where(x => x.Score <= 0);
                }
            }

            result.Value = await query.AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(scoreboard => new ScoreboardItemDto
                {
                    Id = scoreboard.Id,
                    TournamentId = scoreboard.TournamentId,
                    UserId = scoreboard.UserId,
                    Score = scoreboard.Score
                })
                .GetPagedAsync(request.Page, request.PageSize);
            return result;
        }
    }
}
