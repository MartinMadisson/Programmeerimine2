using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Predictions
{
    public class SavePredictionCommandHandler : IRequestHandler<SavePredictionCommand, OperationResult>
    {
        private readonly IPredictionRepository _predictionRepository;
        private readonly IMatchRepository _matchRepository;
        private readonly IUserRepository _userRepository;

        public SavePredictionCommandHandler(IPredictionRepository predictionRepository,
            IMatchRepository matchRepository,
            IUserRepository userRepository)
        {
            _predictionRepository = predictionRepository;
            _matchRepository = matchRepository;
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(SavePredictionCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            if (await _matchRepository.GetByIdAsync(request.MatchId) == null)
                return result.AddPropertyError("MatchId", "Match not found");
            if (await _userRepository.GetByIdAsync(request.UserId) == null)
                return result.AddPropertyError("UserId", "User not found");

            Prediction item;
            if (request.Id == 0)
            {
                item = new Prediction();
            }
            else
            {
                item = await _predictionRepository.GetByIdAsync(request.Id);
                if (item == null) return result.AddPropertyError("Id", "Prediction not found");
            }

            item.Team1Score = request.Team1Score;
            item.Team2Score = request.Team2Score;
            item.Points = request.Points;
            item.MatchId = request.MatchId;
            item.UserId = request.UserId;

            if (request.Id == 0)
            {
                await _predictionRepository.AddAsync(item);
            }
            else
            {
                await _predictionRepository.UpdateAsync(item);
            }

            return result;
        }
    }
}
