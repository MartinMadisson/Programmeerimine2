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

            result.Value = await _dbContext.Tournaments
                .OrderBy(t => t.Name)
                .Select(t => new PublicTournamentDto { Id = t.Id, Name = t.Name })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
