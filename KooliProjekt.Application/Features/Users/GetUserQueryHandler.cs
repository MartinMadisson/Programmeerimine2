using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, OperationResult<UserDto>>
    {
        private readonly IUserRepository _userRepository;
        public GetUserQueryHandler(IUserRepository userRepository) { _userRepository = userRepository; }

        public async Task<OperationResult<UserDto>> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<UserDto>();

            var user = await _userRepository.GetByIdAsync(request.Id);
            if (user == null)
            {
                return result;
            }

            result.Value = new UserDto
            {
                Id = user.id,
                Username = user.username,
                IsAdmin = user.IsAdmin
            };

            return result;
        }
    }
}
