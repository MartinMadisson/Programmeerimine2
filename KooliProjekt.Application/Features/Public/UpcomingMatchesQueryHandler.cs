using System;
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
    public class UpcomingMatchesQueryHandler : IRequestHandler<UpcomingMatchesQuery, OperationResult<PagedResult<PublicMatchDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public UpcomingMatchesQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<PublicMatchDto>>> Handle(UpcomingMatchesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PublicMatchDto>>();
            var userId = _userProvider.UserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }
            var myId = userId.Value;

            var now = DateTime.Now;
            var matches = _dbContext.Matches.Where(m => m.Date > now);
            if (request.TournamentId != null)
            {
                var tournamentId = request.TournamentId.Value;
                matches = matches.Where(m => m.TournamentId == tournamentId);
            }

            // Mängud on avalikud andmed, ennustuse väljad täidetakse ainult SELLE kasutaja andmetega
            result.Value = await PublicQueries.MatchesFor(_dbContext, matches, myId)
                .OrderBy(m => m.Date)
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
