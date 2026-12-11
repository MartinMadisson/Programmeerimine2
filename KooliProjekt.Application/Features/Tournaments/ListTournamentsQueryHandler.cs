using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
namespace KooliProjekt.Application.Features.Tournaments
{
    public class ListTournamentsQueryHandler : IRequestHandler<ListTournamentsQuery, OperationResult<PagedResult<TournamentItemDto>>>
    {
        private readonly ITournamentRepository _tournamentRepository;
        public ListTournamentsQueryHandler(ITournamentRepository tournamentRepository) { _tournamentRepository = tournamentRepository; }
        public async Task<OperationResult<PagedResult<TournamentItemDto>>> Handle(ListTournamentsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<TournamentItemDto>>();
            var tournaments = await _tournamentRepository.ListAsync(request.Page, request.PageSize);

            result.Value = new PagedResult<TournamentItemDto>
            {
                CurrentPage = tournaments.CurrentPage,
                PageCount = tournaments.PageCount,
                PageSize = tournaments.PageSize,
                RowCount = tournaments.RowCount,
                Results = tournaments.Results.Select(tournament => new TournamentItemDto
                {
                    Id = tournament.Id,
                    Name = tournament.Name
                }).ToList()
            };
            return result;
        }
    }
}
