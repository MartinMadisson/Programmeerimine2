using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MatchDetailsQueryHandler : IRequestHandler<MatchDetailsQuery, OperationResult<PublicMatchDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _userProvider;

        public MatchDetailsQueryHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
        {
            _unitOfWork = unitOfWork;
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

            var match = await _unitOfWork.MatchRepository.GetByIdAsync(request.Id);
            if (match == null)
            {
                return result;
            }

            var matches = await PublicQueries.MatchesFor(_unitOfWork, new List<Match> { match }, myId);
            result.Value = matches.FirstOrDefault();

            return result;
        }
    }
}
