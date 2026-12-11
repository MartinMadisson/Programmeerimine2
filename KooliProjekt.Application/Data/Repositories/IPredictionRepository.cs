using System.Collections.Generic;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IPredictionRepository : IBaseRepository<Prediction>
    {
        Task<IList<Prediction>> ListByMatchAsync(int matchId);
        Task<IList<Prediction>> ListByUserAsync(int userId);
        Task<IList<Prediction>> ListByUserAndMatchesAsync(int userId, IEnumerable<int> matchIds);
        Task<bool> HasPredictionAsync(int userId, int matchId);
        Task<PagedResult<Prediction>> ListUpcomingByUserAsync(int userId, int pageNumber, int pageSize);
        Task<PagedResult<Prediction>> ListFinishedByUserAsync(int userId, int pageNumber, int pageSize);
    }
}
