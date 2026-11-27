using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Vaata oma profiili
    public class MyProfileQuery : IRequest<OperationResult<PublicProfileDto>>
    {
    }
}
