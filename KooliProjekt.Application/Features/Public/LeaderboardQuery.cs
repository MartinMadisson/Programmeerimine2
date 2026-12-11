using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Vaata turniiri edetabelit (kasutajanimed ja punktid; IsMe näitab minu rida)
    public class LeaderboardQuery : IRequest<OperationResult<PagedResult<PublicLeaderboardItemDto>>>
    {
        public int TournamentId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int? ScoreFrom { get; set; }
    }
}
