using MediatR;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
namespace KooliProjekt.Application.Features.Scoreboards
{
    public class ListScoreboardsQuery : IRequest<OperationResult<PagedResult<ScoreboardItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int? TournamentId { get; set; }
        public int? UserId { get; set; }

        public int? ScoreFrom { get; set; }
        public int? ScoreTo { get; set; }

        public bool? HasScore { get; set; }
    }
}
