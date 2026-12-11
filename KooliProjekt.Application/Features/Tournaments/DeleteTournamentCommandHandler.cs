using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class DeleteTournamentCommandHandler : IRequestHandler<DeleteTournamentCommand, OperationResult>
    {
        private readonly ITournamentRepository _tournamentRepository;
        public DeleteTournamentCommandHandler(ITournamentRepository tournamentRepository) { _tournamentRepository = tournamentRepository; }

        public async Task<OperationResult> Handle(DeleteTournamentCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = await _tournamentRepository.GetByIdAsync(request.Id);
            if (item == null) return result.AddPropertyError("Id", "Tournament not found");

            await _tournamentRepository.DeleteAsync(request.Id);
            return result;
        }
    }
}
