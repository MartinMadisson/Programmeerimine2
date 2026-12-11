using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class GetTournamentQueryHandler : IRequestHandler<GetTournamentQuery, OperationResult<TournamentDto>>
    {
        private readonly ITournamentRepository _tournamentRepository;
        public GetTournamentQueryHandler(ITournamentRepository tournamentRepository) { _tournamentRepository = tournamentRepository; }

        public async Task<OperationResult<TournamentDto>> Handle(GetTournamentQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<TournamentDto>();

            var tournament = await _tournamentRepository.GetByIdAsync(request.Id);
            if (tournament == null)
            {
                return result;
            }

            result.Value = new TournamentDto
            {
                Id = tournament.Id,
                Name = tournament.Name
            };

            return result;
        }
    }
}
