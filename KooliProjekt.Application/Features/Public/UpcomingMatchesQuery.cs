using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Vaata mänge, millele saab veel ennustada (alustamata mängud). Võib filtreerida turniiri järgi.
    public class UpcomingMatchesQuery : IRequest<OperationResult<PagedResult<PublicMatchDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int? TournamentId { get; set; }
    }
}
