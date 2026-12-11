using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class PlayerRepository : BaseRepository<Player>, IPlayerRepository
    {
        public PlayerRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<PagedResult<Player>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Players
                .AsNoTracking()
                .OrderByDescending(player => player.Id)
                .GetPagedAsync(pageNumber, pageSize);
        }
    }
}
