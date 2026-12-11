using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Features.Teams
{
    public class ListTeamsQueryHandler : IRequestHandler<ListTeamsQuery, OperationResult<PagedResult<TeamItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        public ListTeamsQueryHandler(ApplicationDbContext dbContext) { _dbContext = dbContext; }
        public async Task<OperationResult<PagedResult<TeamItemDto>>> Handle(ListTeamsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<TeamItemDto>>();
            result.Value = PagedResult<TeamItemDto>.Empty(request.PageSize);

            if (request.TournamentId <= 0)
            {
                return result;
            }

            // Turniiris osalev tiim on alati mänginud vähemalt ühe mängu
            if (request.HasMatches == false && request.TournamentId.HasValue)
            {
                return result;
            }

            // Nimi on andmebaasis kuni 100 märki
            if (request.Name?.Trim().Length > 100)
            {
                return result;
            }

            var query = _dbContext.Teams.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(x => x.Name.Contains(name));
            }

            if (request.TournamentId.HasValue)
            {
                var tournamentId = request.TournamentId.Value;
                query = query.Where(x => _dbContext.Matches.Any(m =>
                    m.TournamentId == tournamentId && (m.Teamt1Id == x.Id || m.Team2Id == x.Id)));
            }

            if (request.HasMatches.HasValue)
            {
                if (request.HasMatches.Value)
                {
                    query = query.Where(x => _dbContext.Matches.Any(m => m.Teamt1Id == x.Id || m.Team2Id == x.Id));
                }
                else
                {
                    query = query.Where(x => !_dbContext.Matches.Any(m => m.Teamt1Id == x.Id || m.Team2Id == x.Id));
                }
            }

            result.Value = await query.AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(team => new TeamItemDto
                {
                    Id = team.Id,
                    Name = team.Name
                })
                .GetPagedAsync(request.Page, request.PageSize);
            return result;
        }
    }
}
