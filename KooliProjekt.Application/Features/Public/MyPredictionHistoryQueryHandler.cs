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
    public class MyPredictionHistoryQueryHandler : IRequestHandler<MyPredictionHistoryQuery, OperationResult<PagedResult<PublicPredictionDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyPredictionHistoryQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<PublicPredictionDto>>> Handle(MyPredictionHistoryQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PublicPredictionDto>>();
            var userId = _userProvider.UserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }
            var myId = userId.Value;

            result.Value = PagedResult<PublicPredictionDto>.Empty(request.PageSize);

            if (request.TournamentId <= 0 || request.RoundId <= 0)
            {
                return result;
            }

            var now = DateTime.Now;

            // Ainult SELLE kasutaja ennustused
            var mine = _dbContext.Predictions.Where(p => p.UserId == myId);

            if (request.TournamentId.HasValue)
            {
                var tournamentId = request.TournamentId.Value;
                mine = mine.Where(p => _dbContext.Matches.Any(m => m.Id == p.MatchId && m.TournamentId == tournamentId));
            }

            var predictions = PublicQueries.PredictionsWithMatch(_dbContext, mine)
                .Where(p => p.MatchDate <= now);

            if (request.RoundId.HasValue)
            {
                var roundId = request.RoundId.Value;
                predictions = predictions.Where(p => p.RoundId == roundId);
            }

            if (request.HasPoints.HasValue)
            {
                if (request.HasPoints.Value)
                {
                    predictions = predictions.Where(p => p.Points > 0);
                }
                else
                {
                    predictions = predictions.Where(p => p.Points <= 0);
                }
            }

            result.Value = await predictions
                .OrderByDescending(p => p.MatchDate)
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
