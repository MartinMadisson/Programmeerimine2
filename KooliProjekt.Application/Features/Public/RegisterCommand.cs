using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Registreeru kasutajaks (tavakasutaja, IsAdmin = false)
    public class RegisterCommand : IRequest<OperationResult<int?>>, ITransactional
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
