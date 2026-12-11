using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Vaata turniire (avalik info)
    public class TournamentsQuery : IRequest<OperationResult<PagedResult<PublicTournamentDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string Name { get; set; }
    }
}
