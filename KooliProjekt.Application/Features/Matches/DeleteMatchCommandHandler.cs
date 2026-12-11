using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Matches
{
    public class DeleteMatchCommandHandler : IRequestHandler<DeleteMatchCommand, OperationResult>
    {
        private readonly IMatchRepository _matchRepository;
        public DeleteMatchCommandHandler(IMatchRepository matchRepository) { _matchRepository = matchRepository; }

        public async Task<OperationResult> Handle(DeleteMatchCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = await _matchRepository.GetByIdAsync(request.Id);
            if (item == null) return result.AddPropertyError("Id", "Match not found");

            await _matchRepository.DeleteAsync(request.Id);
            return result;
        }
    }
}
