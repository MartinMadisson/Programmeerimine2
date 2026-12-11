using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class TournamentsQueryHandler : IRequestHandler<TournamentsQuery, OperationResult<PagedResult<PublicTournamentDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public TournamentsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<PublicTournamentDto>>> Handle(TournamentsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PublicTournamentDto>>();
            result.Value = PagedResult<PublicTournamentDto>.Empty(request.PageSize);

            // Nimi on andmebaasis kuni 100 märki
            if (request.Name?.Trim().Length > 100)
            {
                return result;
            }

            var query = _dbContext.Tournaments.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(t => t.Name.Contains(name));
            }

            result.Value = await query
                .OrderBy(t => t.Name)
                .Select(t => new PublicTournamentDto { Id = t.Id, Name = t.Name })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
