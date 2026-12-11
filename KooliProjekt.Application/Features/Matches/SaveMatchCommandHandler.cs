using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Matches
{
    public class SaveMatchCommandHandler : IRequestHandler<SaveMatchCommand, OperationResult>
    {
        private readonly IMatchRepository _matchRepository;
        private readonly ITournamentRepository _tournamentRepository;
        private readonly ITeamRepository _teamRepository;

        public SaveMatchCommandHandler(IMatchRepository matchRepository,
            ITournamentRepository tournamentRepository,
            ITeamRepository teamRepository)
        {
            _matchRepository = matchRepository;
            _tournamentRepository = tournamentRepository;
            _teamRepository = teamRepository;
        }

        public async Task<OperationResult> Handle(SaveMatchCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            if (await _tournamentRepository.GetByIdAsync(request.TournamentId) == null)
                return result.AddPropertyError("TournamentId", "Tournament not found");
            if (await _teamRepository.GetByIdAsync(request.Teamt1Id) == null)
                return result.AddPropertyError("Teamt1Id", "Team not found");
            if (await _teamRepository.GetByIdAsync(request.Team2Id) == null)
                return result.AddPropertyError("Team2Id", "Team not found");

            Match item;
            if (request.Id == 0)
            {
                item = new Match();
            }
            else
            {
                item = await _matchRepository.GetByIdAsync(request.Id);
                if (item == null) return result.AddPropertyError("Id", "Match not found");
            }

            item.Date = request.Date;
            item.TournamentId = request.TournamentId;
            item.Teamt1Id = request.Teamt1Id;
            item.Team2Id = request.Team2Id;
            item.Team1Score = request.Team1Score;
            item.Team2Score = request.Team2Score;
            item.RoundId = request.RoundId;

            if (request.Id == 0)
            {
                await _matchRepository.AddAsync(item);
            }
            else
            {
                await _matchRepository.UpdateAsync(item);
            }

            return result;
        }
    }
}
