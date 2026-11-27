using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MatchDetailsQueryHandler : IRequestHandler<MatchDetailsQuery, OperationResult<PublicMatchDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MatchDetailsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PublicMatchDto>> Handle(MatchDetailsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PublicMatchDto>();
            var userId = _userProvider.UserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }
            var myId = userId.Value;

            var matchId = request.Id;
            var matches = _dbContext.Matches.Where(m => m.Id == matchId);

            result.Value = await PublicQueries.MatchesFor(_dbContext, matches, myId)
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}
