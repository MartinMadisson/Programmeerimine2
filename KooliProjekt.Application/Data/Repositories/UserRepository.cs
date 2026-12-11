using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<PagedResult<User>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Users
                .AsNoTracking()
                .OrderByDescending(user => user.id)
                .GetPagedAsync(pageNumber, pageSize);
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            return await DbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.username == username);
        }

        public async Task<IList<User>> GetByIdsAsync(IEnumerable<int> ids)
        {
            return await DbContext.Users
                .AsNoTracking()
                .Where(user => ids.Contains(user.id))
                .ToListAsync();
        }

        // Suur- ja väiketähtede vahet ei tehta; exceptUserId on kasutaja ise (nime muutmisel)
        public async Task<bool> IsUsernameTakenAsync(string username, int exceptUserId = 0)
        {
            return await DbContext.Users
                .AnyAsync(user => user.id != exceptUserId && user.username.ToLower() == username.ToLower());
        }
    }
}
