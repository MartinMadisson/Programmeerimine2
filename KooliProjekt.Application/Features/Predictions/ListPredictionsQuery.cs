using MediatR;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
namespace KooliProjekt.Application.Features.Predictions
{
    public class ListPredictionsQuery : IRequest<OperationResult<PagedResult<PredictionItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int? MatchId { get; set; }
        public int? UserId { get; set; }

        public int? PointsFrom { get; set; }
        public int? PointsTo { get; set; }

        public bool? HasPoints { get; set; }
    }
}
