using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class DeleteScoreboardCommandHandler : IRequestHandler<DeleteScoreboardCommand, OperationResult>
    {
        private readonly IScoreboardRepository _scoreboardRepository;
        public DeleteScoreboardCommandHandler(IScoreboardRepository scoreboardRepository) { _scoreboardRepository = scoreboardRepository; }

        public async Task<OperationResult> Handle(DeleteScoreboardCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = await _scoreboardRepository.GetByIdAsync(request.Id);
            if (item == null) return result.AddPropertyError("Id", "Scoreboard not found");

            await _scoreboardRepository.DeleteAsync(request.Id);
            return result;
        }
    }
}
