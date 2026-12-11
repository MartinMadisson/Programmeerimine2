using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class GetScoreboardQueryHandler : IRequestHandler<GetScoreboardQuery, OperationResult<ScoreboardDto>>
    {
        private readonly IScoreboardRepository _scoreboardRepository;
        public GetScoreboardQueryHandler(IScoreboardRepository scoreboardRepository) { _scoreboardRepository = scoreboardRepository; }

        public async Task<OperationResult<ScoreboardDto>> Handle(GetScoreboardQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<ScoreboardDto>();

            var scoreboard = await _scoreboardRepository.GetByIdAsync(request.Id);
            if (scoreboard == null)
            {
                return result;
            }

            result.Value = new ScoreboardDto
            {
                Id = scoreboard.Id,
                TournamentId = scoreboard.TournamentId,
                UserId = scoreboard.UserId,
                Score = scoreboard.Score
            };

            return result;
        }
    }
}
