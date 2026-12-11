using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
namespace KooliProjekt.Application.Features.Matches
{
    public class ListMatchesQueryHandler : IRequestHandler<ListMatchesQuery, OperationResult<PagedResult<MatchItemDto>>>
    {
        private readonly IMatchRepository _matchRepository;
        public ListMatchesQueryHandler(IMatchRepository matchRepository) { _matchRepository = matchRepository; }
        public async Task<OperationResult<PagedResult<MatchItemDto>>> Handle(ListMatchesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<MatchItemDto>>();
            var matches = await _matchRepository.ListAsync(request.Page, request.PageSize);

            result.Value = new PagedResult<MatchItemDto>
            {
                CurrentPage = matches.CurrentPage,
                PageCount = matches.PageCount,
                PageSize = matches.PageSize,
                RowCount = matches.RowCount,
                Results = matches.Results.Select(match => new MatchItemDto
                {
                    Id = match.Id,
                    Date = match.Date,
                    TournamentId = match.TournamentId,
                    Teamt1Id = match.Teamt1Id,
                    Team2Id = match.Team2Id,
                    Team1Score = match.Team1Score,
                    Team2Score = match.Team2Score,
                    RoundId = match.RoundId
                }).ToList()
            };
            return result;
        }
    }
}
