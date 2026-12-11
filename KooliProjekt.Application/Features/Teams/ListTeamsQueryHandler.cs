using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
namespace KooliProjekt.Application.Features.Teams
{
    public class ListTeamsQueryHandler : IRequestHandler<ListTeamsQuery, OperationResult<PagedResult<TeamItemDto>>>
    {
        private readonly ITeamRepository _teamRepository;
        public ListTeamsQueryHandler(ITeamRepository teamRepository) { _teamRepository = teamRepository; }
        public async Task<OperationResult<PagedResult<TeamItemDto>>> Handle(ListTeamsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<TeamItemDto>>();
            var teams = await _teamRepository.ListAsync(request.Page, request.PageSize);

            result.Value = new PagedResult<TeamItemDto>
            {
                CurrentPage = teams.CurrentPage,
                PageCount = teams.PageCount,
                PageSize = teams.PageSize,
                RowCount = teams.RowCount,
                Results = teams.Results.Select(team => new TeamItemDto
                {
                    Id = team.Id,
                    Name = team.Name
                }).ToList()
            };
            return result;
        }
    }
}
