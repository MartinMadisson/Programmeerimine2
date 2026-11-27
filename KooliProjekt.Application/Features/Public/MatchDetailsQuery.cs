using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Vaata ühe mängu andmeid (koos minu ennustusega)
    public class MatchDetailsQuery : IRequest<OperationResult<PublicMatchDto>>
    {
        public int Id { get; set; }
    }
}
