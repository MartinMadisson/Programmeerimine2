using System.Collections.Generic;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface ITournamentRepository : IBaseRepository<Tournament>
    {
        Task<IList<Tournament>> GetByIdsAsync(IEnumerable<int> ids);
        Task<PagedResult<Tournament>> ListOrderedByNameAsync(int pageNumber, int pageSize);
    }
}
