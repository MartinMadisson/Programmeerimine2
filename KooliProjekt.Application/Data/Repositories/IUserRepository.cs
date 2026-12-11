using System.Collections.Generic;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUserRepository : IBaseRepository<User>
    {
        Task<User> GetByUsernameAsync(string username);
        Task<IList<User>> GetByIdsAsync(IEnumerable<int> ids);
        Task<bool> IsUsernameTakenAsync(string username, int exceptUserId = 0);
    }
}
