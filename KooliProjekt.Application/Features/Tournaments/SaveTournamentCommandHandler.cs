using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class SaveTournamentCommandHandler : IRequestHandler<SaveTournamentCommand, OperationResult>
    {
        private readonly ITournamentRepository _tournamentRepository;
        public SaveTournamentCommandHandler(ITournamentRepository tournamentRepository) { _tournamentRepository = tournamentRepository; }

        public async Task<OperationResult> Handle(SaveTournamentCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            Tournament item;
            if (request.Id == 0)
            {
                item = new Tournament();
            }
            else
            {
                item = await _tournamentRepository.GetByIdAsync(request.Id);
                if (item == null) return result.AddPropertyError("Id", "Tournament not found");
            }

            item.Name = request.Name;

            if (request.Id == 0)
            {
                await _tournamentRepository.AddAsync(item);
            }
            else
            {
                await _tournamentRepository.UpdateAsync(item);
            }

            return result;
        }
    }
}
