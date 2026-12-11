using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Predictions
{
    public class DeletePredictionCommandHandler : IRequestHandler<DeletePredictionCommand, OperationResult>
    {
        private readonly IPredictionRepository _predictionRepository;
        public DeletePredictionCommandHandler(IPredictionRepository predictionRepository) { _predictionRepository = predictionRepository; }

        public async Task<OperationResult> Handle(DeletePredictionCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = await _predictionRepository.GetByIdAsync(request.Id);
            if (item == null) return result.AddPropertyError("Id", "Prediction not found");

            await _predictionRepository.DeleteAsync(request.Id);
            return result;
        }
    }
}
