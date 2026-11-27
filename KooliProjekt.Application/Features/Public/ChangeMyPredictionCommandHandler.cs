using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeMyPredictionCommandHandler : IRequestHandler<ChangeMyPredictionCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public ChangeMyPredictionCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(ChangeMyPredictionCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var userId = _userProvider.UserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }
            var myId = userId.Value;

            // Otsime ainult SELLE kasutaja ennustuste hulgast. Teise kasutaja ennustus = "ei leitud".
            var prediction = await _dbContext.Predictions
                .Where(p => p.Id == request.PredictionId && p.UserId == myId)
                .FirstOrDefaultAsync(cancellationToken);
            if (prediction == null)
            {
                return result.AddPropertyError("PredictionId", "Prediction not found.");
            }

            var match = await _dbContext.Matches
                .AsNoTracking()
                .Where(m => m.Id == prediction.MatchId)
                .FirstOrDefaultAsync(cancellationToken);
            if (match == null || match.Date <= DateTime.Now)
            {
                return result.AddPropertyError("PredictionId", "The match has already started, the prediction can no longer be changed.");
            }

            prediction.Team1Score = request.Team1Score;
            prediction.Team2Score = request.Team2Score;
            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
