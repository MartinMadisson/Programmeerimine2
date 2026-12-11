using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class UpcomingMatchesQueryHandler : IRequestHandler<UpcomingMatchesQuery, OperationResult<PagedResult<PublicMatchDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public UpcomingMatchesQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<PublicMatchDto>>> Handle(UpcomingMatchesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PublicMatchDto>>();
            var userId = _userProvider.UserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }
            var myId = userId.Value;

            result.Value = PagedResult<PublicMatchDto>.Empty(request.PageSize);

            if (request.TeamId <= 0 || request.RoundId <= 0)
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

            // Siin on ainult tulevased mängud, minevikus lõppev vahemik ei leia midagi
            if (dateTo <= now)
            {
                return result;
            }

            var matches = _dbContext.Matches.Where(m => m.Date > now);
            if (request.TournamentId != null)
            {
                var tournamentId = request.TournamentId.Value;
                matches = matches.Where(m => m.TournamentId == tournamentId);
            }

            if (request.TeamId.HasValue)
            {
                var teamId = request.TeamId.Value;
                matches = matches.Where(m => m.Teamt1Id == teamId || m.Team2Id == teamId);
            }

            if (request.RoundId.HasValue)
            {
                var roundId = request.RoundId.Value;
                matches = matches.Where(m => m.RoundId == roundId);
            }

            if (request.DateFrom.HasValue)
            {
                var dateFrom = request.DateFrom.Value;
                matches = matches.Where(m => m.Date >= dateFrom);
            }

            if (dateTo.HasValue)
            {
                var dateToValue = dateTo.Value;
                matches = matches.Where(m => m.Date < dateToValue);
            }

            if (request.IsPredicted.HasValue)
            {
                if (request.IsPredicted.Value)
                {
                    matches = matches.Where(m => _dbContext.Predictions.Any(p => p.MatchId == m.Id && p.UserId == myId));
                }
                else
                {
                    matches = matches.Where(m => !_dbContext.Predictions.Any(p => p.MatchId == m.Id && p.UserId == myId));
                }
            }

            // Mängud on avalikud andmed, ennustuse väljad täidetakse ainult SELLE kasutaja andmetega
            result.Value = await PublicQueries.MatchesFor(_dbContext, matches, myId)
                .OrderBy(m => m.Date)
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
