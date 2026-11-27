using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Muuda oma kasutajanime
    public class ChangeUsernameCommand : IRequest<OperationResult>, ITransactional
    {
        public string NewUsername { get; set; }
    }
}
