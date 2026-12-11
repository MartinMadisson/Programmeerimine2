using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class CancelMyPredictionCommandHandler : IRequestHandler<CancelMyPredictionCommand, OperationResult>
    {
        private readonly IPredictionRepository _predictionRepository;
        private readonly IMatchRepository _matchRepository;
        private readonly IUserProvider _userProvider;

        public CancelMyPredictionCommandHandler(IPredictionRepository predictionRepository,
            IMatchRepository matchRepository,
            IUserProvider userProvider)
        {
            _predictionRepository = predictionRepository;
            _matchRepository = matchRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(CancelMyPredictionCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var userId = _userProvider.UserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }
            var myId = userId.Value;

            var prediction = await _predictionRepository.GetByIdAsync(request.PredictionId);
            if (prediction == null || prediction.UserId != myId)
            {
                return result.AddPropertyError("PredictionId", "Prediction not found.");
            }

            var match = await _matchRepository.GetByIdAsync(prediction.MatchId);
            if (match == null || match.Date <= DateTime.Now)
            {
                return result.AddPropertyError("PredictionId", "The match has already started, the prediction can no longer be cancelled.");
            }

            await _predictionRepository.DeleteAsync(prediction.Id);

            return result;
        }
    }
}
