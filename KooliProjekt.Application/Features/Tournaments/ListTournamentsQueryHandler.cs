using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Features.Tournaments
{
    public class ListTournamentsQueryHandler : IRequestHandler<ListTournamentsQuery, OperationResult<PagedResult<TournamentItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        public ListTournamentsQueryHandler(ApplicationDbContext dbContext) { _dbContext = dbContext; }
        public async Task<OperationResult<PagedResult<TournamentItemDto>>> Handle(ListTournamentsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<TournamentItemDto>>();
            result.Value = PagedResult<TournamentItemDto>.Empty(request.PageSize);

            // Nimi on andmebaasis kuni 100 märki
            if (request.Name?.Trim().Length > 100)
            {
                return result;
            }

            var query = _dbContext.Tournaments.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(x => x.Name.Contains(name));
            }

            if (request.HasMatches.HasValue)
            {
                if (request.HasMatches.Value)
                {
                    query = query.Where(x => _dbContext.Matches.Any(m => m.TournamentId == x.Id));
                }
                else
                {
                    query = query.Where(x => !_dbContext.Matches.Any(m => m.TournamentId == x.Id));
                }
            }

            result.Value = await query.AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(tournament => new TournamentItemDto
                {
                    Id = tournament.Id,
                    Name = tournament.Name
                })
                .GetPagedAsync(request.Page, request.PageSize);
            return result;
        }
    }
}
