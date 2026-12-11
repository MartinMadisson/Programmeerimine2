using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class ScoreboardRepository : BaseRepository<Scoreboard>, IScoreboardRepository
    {
        public ScoreboardRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<PagedResult<Scoreboard>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Scoreboards
                .AsNoTracking()
                .OrderByDescending(scoreboard => scoreboard.Id)
                .GetPagedAsync(pageNumber, pageSize);
        }

        // Edetabel: suurem skoor eespool, võrdse skoori korral kasutajanime järgi
        public async Task<PagedResult<Scoreboard>> ListByTournamentAsync(int tournamentId, int pageNumber, int pageSize)
        {
            var query = from s in DbContext.Scoreboards
                        join u in DbContext.Users on s.UserId equals u.id
                        where s.TournamentId == tournamentId
                        orderby s.Score descending, u.username
                        select s;

            return await query
                .AsNoTracking()
                .GetPagedAsync(pageNumber, pageSize);
        }
    }
}
