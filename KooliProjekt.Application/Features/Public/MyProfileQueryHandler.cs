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
    public class MyProfileQueryHandler : IRequestHandler<MyProfileQuery, OperationResult<PublicProfileDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyProfileQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PublicProfileDto>> Handle(MyProfileQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PublicProfileDto>();
            var userId = _userProvider.UserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }
            var myId = userId.Value;

            var user = await _dbContext.Users
                .AsNoTracking()
                .Where(u => u.id == myId)
                .FirstOrDefaultAsync(cancellationToken);
            if (user == null)
            {
                return result;
            }

            var predictions = _dbContext.Predictions.Where(p => p.UserId == myId);

            result.Value = new PublicProfileDto
            {
                Id = user.id,
                Username = user.username,
                IsAdmin = user.IsAdmin,
                PredictionsCount = await predictions.CountAsync(cancellationToken),
                TotalPoints = await predictions.SumAsync(p => p.Points, cancellationToken)
            };

            return result;
        }
    }
}
