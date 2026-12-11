using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyPredictionHistoryQueryHandler : IRequestHandler<MyPredictionHistoryQuery, OperationResult<PagedResult<PublicPredictionDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserProvider _userProvider;

        public MyPredictionHistoryQueryHandler(IUnitOfWork unitOfWork, IUserProvider userProvider)
        {
            _unitOfWork = unitOfWork;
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

            // Ainult SELLE kasutaja ennustused mängudele, mis on juba alanud
            var predictions = await _unitOfWork.PredictionRepository.ListFinishedByUserAsync(myId, request.Page, request.PageSize);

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
