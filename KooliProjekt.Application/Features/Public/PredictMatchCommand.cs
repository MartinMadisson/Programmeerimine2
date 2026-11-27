using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Ennusta mängu tulemust. Tagastab uue ennustuse id.
    public class PredictMatchCommand : IRequest<OperationResult<int?>>, ITransactional
    {
        public int MatchId { get; set; }
        public int Team1Score { get; set; }
        public int Team2Score { get; set; }
    }
}
