using System.Collections.Generic;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface ITeamRepository : IBaseRepository<Team>
    {
        Task<IList<Team>> GetByIdsAsync(IEnumerable<int> ids);
    }
}
