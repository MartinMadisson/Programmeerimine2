using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class LeaderboardQueryHandler : IRequestHandler<LeaderboardQuery, OperationResult<PagedResult<PublicLeaderboardItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public LeaderboardQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<PublicLeaderboardItemDto>>> Handle(LeaderboardQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PublicLeaderboardItemDto>>();
            var userId = _userProvider.UserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }
            var myId = userId.Value;

            var tournamentId = request.TournamentId;

            var query = from s in _dbContext.Scoreboards
                        join u in _dbContext.Users on s.UserId equals u.id
                        where s.TournamentId == tournamentId
                        orderby s.Score descending, u.username
                        select new PublicLeaderboardItemDto
                        {
                            Username = u.username,
                            Score = s.Score,
                            IsMe = u.id == myId
                        };

            var page = await query.GetPagedAsync(request.Page, request.PageSize);

            // Koht edetabelis (arvutatakse lehe numbri järgi)
            var rank = (page.CurrentPage - 1) * page.PageSize;
            foreach (var item in page.Results)
            {
                rank++;
                item.Rank = rank;
            }

            result.Value = page;
            return result;
        }
    }
}
