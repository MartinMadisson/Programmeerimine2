using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class LeaderboardQueryHandler : IRequestHandler<LeaderboardQuery, OperationResult<PagedResult<PublicLeaderboardItemDto>>>
    {
        private readonly IScoreboardRepository _scoreboardRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserProvider _userProvider;

        public LeaderboardQueryHandler(IScoreboardRepository scoreboardRepository,
            IUserRepository userRepository,
            IUserProvider userProvider)
        {
            _scoreboardRepository = scoreboardRepository;
            _userRepository = userRepository;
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

            var scoreboards = await _scoreboardRepository.ListByTournamentAsync(request.TournamentId, request.Page, request.PageSize);

            var userIds = scoreboards.Results.Select(s => s.UserId).Distinct().ToList();
            var users = (await _userRepository.GetByIdsAsync(userIds)).ToDictionary(u => u.id);

            var page = new PagedResult<PublicLeaderboardItemDto>
            {
                CurrentPage = scoreboards.CurrentPage,
                PageCount = scoreboards.PageCount,
                PageSize = scoreboards.PageSize,
                RowCount = scoreboards.RowCount,
                Results = scoreboards.Results.Select(s => new PublicLeaderboardItemDto
                {
                    Username = users.ContainsKey(s.UserId) ? users[s.UserId].username : null,
                    Score = s.Score,
                    IsMe = s.UserId == myId
                }).ToList()
            };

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
