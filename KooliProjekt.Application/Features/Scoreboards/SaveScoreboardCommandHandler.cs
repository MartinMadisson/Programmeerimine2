using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class SaveScoreboardCommandHandler : IRequestHandler<SaveScoreboardCommand, OperationResult>
    {
        private readonly IScoreboardRepository _scoreboardRepository;
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IUserRepository _userRepository;

        public SaveScoreboardCommandHandler(IScoreboardRepository scoreboardRepository,
            ITournamentRepository tournamentRepository,
            IUserRepository userRepository)
        {
            _scoreboardRepository = scoreboardRepository;
            _tournamentRepository = tournamentRepository;
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(SaveScoreboardCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            if (await _tournamentRepository.GetByIdAsync(request.TournamentId) == null)
                return result.AddPropertyError("TournamentId", "Tournament not found");
            if (await _userRepository.GetByIdAsync(request.UserId) == null)
                return result.AddPropertyError("UserId", "User not found");

            Scoreboard item;
            if (request.Id == 0)
            {
                item = new Scoreboard();
            }
            else
            {
                item = await _scoreboardRepository.GetByIdAsync(request.Id);
                if (item == null) return result.AddPropertyError("Id", "Scoreboard not found");
            }

            item.TournamentId = request.TournamentId;
            item.UserId = request.UserId;
            item.Score = request.Score;

            if (request.Id == 0)
            {
                await _scoreboardRepository.AddAsync(item);
            }
            else
            {
                await _scoreboardRepository.UpdateAsync(item);
            }

            return result;
        }
    }
}
