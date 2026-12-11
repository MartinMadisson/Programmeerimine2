using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class DeleteTeamCommandHandler : IRequestHandler<DeleteTeamCommand, OperationResult>
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IFileClient _fileClient;

        public DeleteTeamCommandHandler(ITeamRepository teamRepository, IFileClient fileClient)
        {
            _teamRepository = teamRepository;
            _fileClient = fileClient;
        }

        public async Task<OperationResult> Handle(DeleteTeamCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var item = await _teamRepository.GetByIdAsync(request.Id);
            if (item == null) return result.AddPropertyError("Id", "Team not found");

            await _teamRepository.DeleteAsync(request.Id);

            // Kustuta ka tiimiga seotud failid
            var store = FileStore.ForTeam(request.Id);
            var files = await _fileClient.List(store);
            foreach (var file in files)
            {
                await _fileClient.Delete(file, store);
            }

            return result;
        }
    }
}
