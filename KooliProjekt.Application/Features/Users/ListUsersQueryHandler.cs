using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        public ListUsersQueryHandler(ApplicationDbContext dbContext) { _dbContext = dbContext; }
        public async Task<OperationResult<PagedResult<UserItemDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<UserItemDto>>();
            result.Value = PagedResult<UserItemDto>.Empty(request.PageSize);

            // Kasutajanimi on andmebaasis kuni 50 märki
            if (request.Username?.Trim().Length > 50)
            {
                return result;
            }

            var query = _dbContext.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Username))
            {
                var username = request.Username.Trim();
                query = query.Where(x => x.username.Contains(username));
            }

            if (request.IsAdmin.HasValue)
            {
                var isAdmin = request.IsAdmin.Value;
                query = query.Where(x => x.IsAdmin == isAdmin);
            }

            if (request.HasPredictions.HasValue)
            {
                if (request.HasPredictions.Value)
                {
                    query = query.Where(x => _dbContext.Predictions.Any(p => p.UserId == x.id));
                }
                else
                {
                    query = query.Where(x => !_dbContext.Predictions.Any(p => p.UserId == x.id));
                }
            }

            result.Value = await query.AsNoTracking()
                .OrderByDescending(x => x.id)
                .Select(user => new UserItemDto
                {
                    Id = user.id,
                    Username = user.username,
                    IsAdmin = user.IsAdmin
                })
                .GetPagedAsync(request.Page, request.PageSize);
            return result;
        }
    }
}
