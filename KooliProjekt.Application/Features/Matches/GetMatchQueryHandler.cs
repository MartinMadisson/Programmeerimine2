using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Matches
{
    public class GetMatchQueryHandler : IRequestHandler<GetMatchQuery, OperationResult<MatchDto>>
    {
        private readonly IMatchRepository _matchRepository;
        private readonly IPredictionRepository _predictionRepository;

        public GetMatchQueryHandler(IMatchRepository matchRepository, IPredictionRepository predictionRepository)
        {
            _matchRepository = matchRepository;
            _predictionRepository = predictionRepository;
        }

        public async Task<OperationResult<MatchDto>> Handle(GetMatchQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<MatchDto>();

            var match = await _matchRepository.GetByIdAsync(request.Id);
            if (match == null)
            {
                return result;
            }

            var predictions = await _predictionRepository.ListByMatchAsync(match.Id);

            result.Value = new MatchDto
            {
                Id = match.Id,
                Date = match.Date,
                TournamentId = match.TournamentId,
                Teamt1Id = match.Teamt1Id,
                Team2Id = match.Team2Id,
                Team1Score = match.Team1Score,
                Team2Score = match.Team2Score,
                RoundId = match.RoundId,
                Predictions = predictions.Select(p => new PredictionDto
                {
                    Id = p.Id,
                    Team1Score = p.Team1Score,
                    Team2Score = p.Team2Score,
                    Points = p.Points,
                    MatchId = p.MatchId,
                    UserId = p.UserId
                }).ToList()
            };

            return result;
        }
    }
}
