using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Predictions
{
    public class GetPredictionQueryHandler : IRequestHandler<GetPredictionQuery, OperationResult<PredictionDto>>
    {
        private readonly IPredictionRepository _predictionRepository;
        public GetPredictionQueryHandler(IPredictionRepository predictionRepository) { _predictionRepository = predictionRepository; }

        public async Task<OperationResult<PredictionDto>> Handle(GetPredictionQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PredictionDto>();

            var prediction = await _predictionRepository.GetByIdAsync(request.Id);
            if (prediction == null)
            {
                return result;
            }

            result.Value = new PredictionDto
            {
                Id = prediction.Id,
                Team1Score = prediction.Team1Score,
                Team2Score = prediction.Team2Score,
                Points = prediction.Points,
                MatchId = prediction.MatchId,
                UserId = prediction.UserId
            };

            return result;
        }
    }
}
