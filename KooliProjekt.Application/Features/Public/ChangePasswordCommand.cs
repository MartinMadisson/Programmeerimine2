using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Muuda oma parooli (vana parool tuleb ette näidata)
    public class ChangePasswordCommand : IRequest<OperationResult>, ITransactional
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
