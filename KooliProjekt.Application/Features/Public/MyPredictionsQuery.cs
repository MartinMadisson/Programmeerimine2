using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Vaata oma ennustusi mängudele, mis pole veel alanud (neid saab veel muuta)
    public class MyPredictionsQuery : IRequest<OperationResult<PagedResult<PublicPredictionDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int? TournamentId { get; set; }
        public int? RoundId { get; set; }
    }
}
