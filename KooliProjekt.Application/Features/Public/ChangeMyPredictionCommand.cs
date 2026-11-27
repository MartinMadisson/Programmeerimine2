using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Muuda oma ennustust (enne mängu algust)
    public class ChangeMyPredictionCommand : IRequest<OperationResult>, ITransactional
    {
        public int PredictionId { get; set; }
        public int Team1Score { get; set; }
        public int Team2Score { get; set; }
    }
}
