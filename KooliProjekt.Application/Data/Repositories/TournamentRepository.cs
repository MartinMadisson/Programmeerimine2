using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class TournamentRepository : BaseRepository<Tournament>, ITournamentRepository
    {
        public TournamentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<PagedResult<Tournament>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Tournaments
                .AsNoTracking()
                .OrderByDescending(tournament => tournament.Id)
                .GetPagedAsync(pageNumber, pageSize);
        }

        public async Task<IList<Tournament>> GetByIdsAsync(IEnumerable<int> ids)
        {
            return await DbContext.Tournaments
                .AsNoTracking()
                .Where(tournament => ids.Contains(tournament.Id))
                .ToListAsync();
        }

        public async Task<PagedResult<Tournament>> ListOrderedByNameAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Tournaments
                .AsNoTracking()
                .OrderBy(tournament => tournament.Name)
                .GetPagedAsync(pageNumber, pageSize);
        }
    }
}
