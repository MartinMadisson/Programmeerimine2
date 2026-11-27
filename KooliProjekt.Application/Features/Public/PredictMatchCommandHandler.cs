using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class PredictMatchCommandHandler : IRequestHandler<PredictMatchCommand, OperationResult<int?>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public PredictMatchCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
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

            var match = await _dbContext.Matches
                .AsNoTracking()
                .Where(m => m.Id == request.MatchId)
                .FirstOrDefaultAsync(cancellationToken);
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
            var alreadyPredicted = await _dbContext.Predictions
                .AnyAsync(p => p.MatchId == request.MatchId && p.UserId == myId, cancellationToken);
            if (alreadyPredicted)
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

            _dbContext.Predictions.Add(prediction);
            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = prediction.Id;
            return result;
        }
    }
}
