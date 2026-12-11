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
        public int? TeamId { get; set; }
        public int? RoundId { get; set; }

        public System.DateTime? DateFrom { get; set; }
        public System.DateTime? DateTo { get; set; }

        public bool? IsPredicted { get; set; }
    }
}
