using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class PredictMatchCommandHandler : IRequestHandler<PredictMatchCommand, OperationResult<int?>>
    {
        private readonly IPredictionRepository _predictionRepository;
        private readonly IMatchRepository _matchRepository;
        private readonly IUserProvider _userProvider;

        public PredictMatchCommandHandler(IPredictionRepository predictionRepository,
            IMatchRepository matchRepository,
            IUserProvider userProvider)
        {
            _predictionRepository = predictionRepository;
            _matchRepository = matchRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int?>> Handle(PredictMatchCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();
            var userId = _userProvider.UserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }
            var myId = userId.Value;

            var match = await _matchRepository.GetByIdAsync(request.MatchId);
            if (match == null)
            {
                return result.AddPropertyError("MatchId", "Match not found.");
            }

            // Tingimus: ennustada saab ainult enne mängu algust
            if (match.Date <= DateTime.Now)
            {
                return result.AddPropertyError("MatchId", "Predictions are closed: this match has already started.");
            }

            // Tingimus: ühele mängule üks ennustus kasutaja kohta
            if (await _predictionRepository.HasPredictionAsync(myId, request.MatchId))
            {
                return result.AddPropertyError("MatchId", "You have already predicted this match. Use ChangeMyPrediction to change it.");
            }

            var prediction = new Prediction
            {
                MatchId = request.MatchId,
                UserId = myId,            // alati sisse loginud kasutaja, mitte päringust
                Team1Score = request.Team1Score,
                Team2Score = request.Team2Score,
                Points = 0
            };

            await _predictionRepository.AddAsync(prediction);

            result.Value = prediction.Id;
            return result;
        }
    }
}
