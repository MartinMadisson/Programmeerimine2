using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Features.Predictions
{
    public class ListPredictionsQueryHandler : IRequestHandler<ListPredictionsQuery, OperationResult<PagedResult<PredictionItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        public ListPredictionsQueryHandler(ApplicationDbContext dbContext) { _dbContext = dbContext; }
        public async Task<OperationResult<PagedResult<PredictionItemDto>>> Handle(ListPredictionsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PredictionItemDto>>();
            result.Value = PagedResult<PredictionItemDto>.Empty(request.PageSize);

            if (request.MatchId <= 0 || request.UserId <= 0)
            {
                return result;
            }

            if (request.PointsTo < 0 || request.PointsFrom > request.PointsTo)
            {
                return result;
            }

            if (request.HasPoints == false && request.PointsFrom > 0)
            {
                return result;
            }

            if (request.HasPoints == true && request.PointsTo <= 0)
            {
                return result;
            }

            var query = _dbContext.Predictions.AsQueryable();

            if (request.MatchId.HasValue)
            {
                var matchId = request.MatchId.Value;
                query = query.Where(x => x.MatchId == matchId);
            }

            if (request.UserId.HasValue)
            {
                var userId = request.UserId.Value;
                query = query.Where(x => x.UserId == userId);
            }

            if (request.PointsFrom.HasValue)
            {
                var pointsFrom = request.PointsFrom.Value;
                query = query.Where(x => x.Points >= pointsFrom);
            }

            if (request.PointsTo.HasValue)
            {
                var pointsTo = request.PointsTo.Value;
                query = query.Where(x => x.Points <= pointsTo);
            }

            if (request.HasPoints.HasValue)
            {
                if (request.HasPoints.Value)
                {
                    query = query.Where(x => x.Points > 0);
                }
                else
                {
                    query = query.Where(x => x.Points <= 0);
                }
            }

            result.Value = await query.AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(prediction => new PredictionItemDto
                {
                    Id = prediction.Id,
                    Team1Score = prediction.Team1Score,
                    Team2Score = prediction.Team2Score,
                    Points = prediction.Points,
                    MatchId = prediction.MatchId,
                    UserId = prediction.UserId
                })
                .GetPagedAsync(request.Page, request.PageSize);
            return result;
        }
    }
}
