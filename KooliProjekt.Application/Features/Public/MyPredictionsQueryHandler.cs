using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyPredictionsQueryHandler : IRequestHandler<MyPredictionsQuery, OperationResult<PagedResult<PublicPredictionDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _userProvider;

        public MyPredictionsQueryHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
        {
            _unitOfWork = unitOfWork;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<PublicPredictionDto>>> Handle(MyPredictionsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PublicPredictionDto>>();
            var userId = _userProvider.UserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }
            var myId = userId.Value;

            // Ainult SELLE kasutaja ennustused mängudele, mis pole veel alanud
            var predictions = await _unitOfWork.PredictionRepository.ListUpcomingByUserAsync(myId, request.Page, request.PageSize);

            result.Value = new PagedResult<PublicPredictionDto>
            {
                CurrentPage = predictions.CurrentPage,
                PageCount = predictions.PageCount,
                PageSize = predictions.PageSize,
                RowCount = predictions.RowCount,
                Results = await PublicQueries.PredictionsWithMatch(_unitOfWork, predictions.Results)
            };

            return result;
        }
    }
}
