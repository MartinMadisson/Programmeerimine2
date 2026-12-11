using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class PredictionRepository : BaseRepository<Prediction>, IPredictionRepository
    {
        public PredictionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<PagedResult<Prediction>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Predictions
                .AsNoTracking()
                .OrderByDescending(prediction => prediction.Id)
                .GetPagedAsync(pageNumber, pageSize);
        }

        public async Task<IList<Prediction>> ListByMatchAsync(int matchId)
        {
            return await DbContext.Predictions
                .AsNoTracking()
                .Where(prediction => prediction.MatchId == matchId)
                .OrderBy(prediction => prediction.Id)
                .ToListAsync();
        }

        public async Task<IList<Prediction>> ListByUserAsync(int userId)
        {
            return await DbContext.Predictions
                .AsNoTracking()
                .Where(prediction => prediction.UserId == userId)
                .ToListAsync();
        }

        public async Task<IList<Prediction>> ListByUserAndMatchesAsync(int userId, IEnumerable<int> matchIds)
        {
            return await DbContext.Predictions
                .AsNoTracking()
                .Where(prediction => prediction.UserId == userId && matchIds.Contains(prediction.MatchId))
                .OrderBy(prediction => prediction.Id)
                .ToListAsync();
        }

        public async Task<bool> HasPredictionAsync(int userId, int matchId)
        {
            return await DbContext.Predictions
                .AnyAsync(prediction => prediction.UserId == userId && prediction.MatchId == matchId);
        }

        // Kasutaja ennustused mängudele, mis pole veel alanud
        public async Task<PagedResult<Prediction>> ListUpcomingByUserAsync(int userId, int pageNumber, int pageSize)
        {
            var now = DateTime.Now;

            var query = from p in DbContext.Predictions
                        join m in DbContext.Matches on p.MatchId equals m.Id
                        join t1 in DbContext.Teams on m.Teamt1Id equals t1.Id
                        join t2 in DbContext.Teams on m.Team2Id equals t2.Id
                        join tr in DbContext.Tournaments on m.TournamentId equals tr.Id
                        where p.UserId == userId && m.Date > now
                        orderby m.Date
                        select p;

            return await query
                .AsNoTracking()
                .GetPagedAsync(pageNumber, pageSize);
        }

        // Kasutaja ennustused mängudele, mis on juba alanud või läbi
        public async Task<PagedResult<Prediction>> ListFinishedByUserAsync(int userId, int pageNumber, int pageSize)
        {
            var now = DateTime.Now;

            var query = from p in DbContext.Predictions
                        join m in DbContext.Matches on p.MatchId equals m.Id
                        join t1 in DbContext.Teams on m.Teamt1Id equals t1.Id
                        join t2 in DbContext.Teams on m.Team2Id equals t2.Id
                        join tr in DbContext.Tournaments on m.TournamentId equals tr.Id
                        where p.UserId == userId && m.Date <= now
                        orderby m.Date descending
                        select p;

            return await query
                .AsNoTracking()
                .GetPagedAsync(pageNumber, pageSize);
        }
    }
}
