using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Vaata oma ennustuste ajalugu: mängud, mis on alanud/lõppenud, koos tegeliku tulemuse ja punktidega
    public class MyPredictionHistoryQuery : IRequest<OperationResult<PagedResult<PublicPredictionDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int? TournamentId { get; set; }
        public int? RoundId { get; set; }

        public bool? HasPoints { get; set; }
    }
}
