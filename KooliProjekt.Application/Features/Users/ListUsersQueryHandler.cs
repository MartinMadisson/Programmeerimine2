using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserItemDto>>>
    {
        private readonly IUserRepository _userRepository;
        public ListUsersQueryHandler(IUserRepository userRepository) { _userRepository = userRepository; }
        public async Task<OperationResult<PagedResult<UserItemDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<UserItemDto>>();
            var users = await _userRepository.ListAsync(request.Page, request.PageSize);

            result.Value = new PagedResult<UserItemDto>
            {
                CurrentPage = users.CurrentPage,
                PageCount = users.PageCount,
                PageSize = users.PageSize,
                RowCount = users.RowCount,
                Results = users.Results.Select(user => new UserItemDto
                {
                    Id = user.id,
                    Username = user.username,
                    IsAdmin = user.IsAdmin
                }).ToList()
            };
            return result;
        }
    }
}
