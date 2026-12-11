using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IScoreboardRepository : IBaseRepository<Scoreboard>
    {
        Task<PagedResult<Scoreboard>> ListByTournamentAsync(int tournamentId, int pageNumber, int pageSize);
    }
}
