using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
namespace KooliProjekt.Application.Features.Predictions
{
    public class ListPredictionsQueryHandler : IRequestHandler<ListPredictionsQuery, OperationResult<PagedResult<PredictionItemDto>>>
    {
        private readonly IPredictionRepository _predictionRepository;
        public ListPredictionsQueryHandler(IPredictionRepository predictionRepository) { _predictionRepository = predictionRepository; }
        public async Task<OperationResult<PagedResult<PredictionItemDto>>> Handle(ListPredictionsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PredictionItemDto>>();
            var predictions = await _predictionRepository.ListAsync(request.Page, request.PageSize);

            result.Value = new PagedResult<PredictionItemDto>
            {
                CurrentPage = predictions.CurrentPage,
                PageCount = predictions.PageCount,
                PageSize = predictions.PageSize,
                RowCount = predictions.RowCount,
                Results = predictions.Results.Select(prediction => new PredictionItemDto
                {
                    Id = prediction.Id,
                    Team1Score = prediction.Team1Score,
                    Team2Score = prediction.Team2Score,
                    Points = prediction.Points,
                    MatchId = prediction.MatchId,
                    UserId = prediction.UserId
                }).ToList()
            };
            return result;
        }
    }
}
