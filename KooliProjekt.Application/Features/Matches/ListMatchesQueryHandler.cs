using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Features.Matches
{
    public class ListMatchesQueryHandler : IRequestHandler<ListMatchesQuery, OperationResult<PagedResult<MatchItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        public ListMatchesQueryHandler(ApplicationDbContext dbContext) { _dbContext = dbContext; }
        public async Task<OperationResult<PagedResult<MatchItemDto>>> Handle(ListMatchesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<MatchItemDto>>();
            result.Value = PagedResult<MatchItemDto>.Empty(request.PageSize);

            if (request.TournamentId <= 0 || request.TeamId <= 0 || request.RoundId <= 0)
            {
                return result;
            }

            var now = DateTime.Now;

            // DateTo kaasab kogu selle päeva
            var dateTo = request.DateTo?.Date.AddDays(1);
            if (request.DateFrom >= dateTo)
            {
                return result;
            }

            // Alanud mäng ei saa olla tulevikus ja alustamata mäng ei saa olla minevikus
            if (request.HasStarted == true && request.DateFrom > now)
            {
                return result;
            }

            if (request.HasStarted == false && dateTo <= now)
            {
                return result;
            }

            var query = _dbContext.Matches.AsQueryable();

            if (request.TournamentId.HasValue)
            {
                var tournamentId = request.TournamentId.Value;
                query = query.Where(m => m.TournamentId == tournamentId);
            }

            if (request.TeamId.HasValue)
            {
                var teamId = request.TeamId.Value;
                query = query.Where(m => m.Teamt1Id == teamId || m.Team2Id == teamId);
            }

            if (request.RoundId.HasValue)
            {
                var roundId = request.RoundId.Value;
                query = query.Where(m => m.RoundId == roundId);
            }

            if (request.DateFrom.HasValue)
            {
                var dateFrom = request.DateFrom.Value;
                query = query.Where(m => m.Date >= dateFrom);
            }

            if (dateTo.HasValue)
            {
                var dateToValue = dateTo.Value;
                query = query.Where(m => m.Date < dateToValue);
            }

            if (request.HasStarted.HasValue)
            {
                if (request.HasStarted.Value)
                {
                    query = query.Where(m => m.Date <= now);
                }
                else
                {
                    query = query.Where(m => m.Date > now);
                }
            }

            if (request.HasPredictions.HasValue)
            {
                if (request.HasPredictions.Value)
                {
                    query = query.Where(m => _dbContext.Predictions.Any(p => p.MatchId == m.Id));
                }
                else
                {
                    query = query.Where(m => !_dbContext.Predictions.Any(p => p.MatchId == m.Id));
                }
            }

            result.Value = await query.AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(match => new MatchItemDto
                {
                    Id = match.Id,
                    Date = match.Date,
                    TournamentId = match.TournamentId,
                    Teamt1Id = match.Teamt1Id,
                    Team2Id = match.Team2Id,
                    Team1Score = match.Team1Score,
                    Team2Score = match.Team2Score,
                    RoundId = match.RoundId
                })
                .GetPagedAsync(request.Page, request.PageSize);
            return result;
        }
    }
}
