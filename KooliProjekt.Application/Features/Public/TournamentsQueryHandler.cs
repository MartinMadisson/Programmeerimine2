using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class TournamentsQueryHandler : IRequestHandler<TournamentsQuery, OperationResult<PagedResult<PublicTournamentDto>>>
    {
        private readonly ITournamentRepository _tournamentRepository;

        public TournamentsQueryHandler(ITournamentRepository tournamentRepository)
        {
            _tournamentRepository = tournamentRepository;
        }

        public async Task<OperationResult<PagedResult<PublicTournamentDto>>> Handle(TournamentsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PublicTournamentDto>>();

            var tournaments = await _tournamentRepository.ListOrderedByNameAsync(request.Page, request.PageSize);

            result.Value = new PagedResult<PublicTournamentDto>
            {
                CurrentPage = tournaments.CurrentPage,
                PageCount = tournaments.PageCount,
                PageSize = tournaments.PageSize,
                RowCount = tournaments.RowCount,
                Results = tournaments.Results.Select(t => new PublicTournamentDto { Id = t.Id, Name = t.Name }).ToList()
            };

            return result;
        }
    }
}
