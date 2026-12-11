using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class MatchRepository : BaseRepository<Match>, IMatchRepository
    {
        public MatchRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<PagedResult<Match>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Matches
                .AsNoTracking()
                .OrderByDescending(match => match.Id)
                .GetPagedAsync(pageNumber, pageSize);
        }

        public async Task<IList<Match>> GetByIdsAsync(IEnumerable<int> ids)
        {
            return await DbContext.Matches
                .AsNoTracking()
                .Where(match => ids.Contains(match.Id))
                .ToListAsync();
        }

        // Join'id jätavad välja mängud, mille tiimi või turniiri pole olemas
        public async Task<PagedResult<Match>> ListUpcomingAsync(int? tournamentId, int pageNumber, int pageSize)
        {
            var now = DateTime.Now;
            var matches = DbContext.Matches.Where(match => match.Date > now);
            if (tournamentId != null)
            {
                var id = tournamentId.Value;
                matches = matches.Where(match => match.TournamentId == id);
            }

            var query = from m in matches
                        join t1 in DbContext.Teams on m.Teamt1Id equals t1.Id
                        join t2 in DbContext.Teams on m.Team2Id equals t2.Id
                        join tr in DbContext.Tournaments on m.TournamentId equals tr.Id
                        orderby m.Date
                        select m;

            return await query
                .AsNoTracking()
                .GetPagedAsync(pageNumber, pageSize);
        }
    }
}
