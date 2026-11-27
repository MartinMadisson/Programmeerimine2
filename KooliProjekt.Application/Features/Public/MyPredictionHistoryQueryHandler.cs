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
    public class MyPredictionHistoryQueryHandler : IRequestHandler<MyPredictionHistoryQuery, OperationResult<PagedResult<PublicPredictionDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyPredictionHistoryQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<PublicPredictionDto>>> Handle(MyPredictionHistoryQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PublicPredictionDto>>();
            var userId = _userProvider.UserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }
            var myId = userId.Value;

            var now = DateTime.Now;

            // Ainult SELLE kasutaja ennustused
            var mine = _dbContext.Predictions.Where(p => p.UserId == myId);

            result.Value = await PublicQueries.PredictionsWithMatch(_dbContext, mine)
                .Where(p => p.MatchDate <= now)
                .OrderByDescending(p => p.MatchDate)
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
