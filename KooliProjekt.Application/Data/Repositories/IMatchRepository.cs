using System.Collections.Generic;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IMatchRepository : IBaseRepository<Match>
    {
        Task<IList<Match>> GetByIdsAsync(IEnumerable<int> ids);
        Task<PagedResult<Match>> ListUpcomingAsync(int? tournamentId, int pageNumber, int pageSize);
    }
}
