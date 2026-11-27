using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Tühista oma ennustus (enne mängu algust)
    public class CancelMyPredictionCommand : IRequest<OperationResult>, ITransactional
    {
        public int PredictionId { get; set; }
    }
}
