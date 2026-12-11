using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class TeamRepository : BaseRepository<Team>, ITeamRepository
    {
        public TeamRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<PagedResult<Team>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Teams
                .AsNoTracking()
                .OrderByDescending(team => team.Id)
                .GetPagedAsync(pageNumber, pageSize);
        }

        public async Task<IList<Team>> GetByIdsAsync(IEnumerable<int> ids)
        {
            return await DbContext.Teams
                .AsNoTracking()
                .Where(team => ids.Contains(team.Id))
                .ToListAsync();
        }
    }
}
