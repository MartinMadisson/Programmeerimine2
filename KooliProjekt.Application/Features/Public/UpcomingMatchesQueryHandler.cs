using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class UpcomingMatchesQueryHandler : IRequestHandler<UpcomingMatchesQuery, OperationResult<PagedResult<PublicMatchDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _userProvider;

        public UpcomingMatchesQueryHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
        {
            _unitOfWork = unitOfWork;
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

            var matches = await _unitOfWork.MatchRepository.ListUpcomingAsync(request.TournamentId, request.Page, request.PageSize);

            // Mängud on avalikud andmed, ennustuse väljad täidetakse ainult SELLE kasutaja andmetega
            result.Value = new PagedResult<PublicMatchDto>
            {
                CurrentPage = matches.CurrentPage,
                PageCount = matches.PageCount,
                PageSize = matches.PageSize,
                RowCount = matches.RowCount,
                Results = await PublicQueries.MatchesFor(_unitOfWork, matches.Results, myId)
            };

            return result;
        }
    }
}
