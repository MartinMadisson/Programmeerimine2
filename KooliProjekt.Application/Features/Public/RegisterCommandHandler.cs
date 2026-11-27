using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Football_prediction_MartinM;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, OperationResult<int?>>
    {
        private readonly ApplicationDbContext _dbContext;

        public RegisterCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<int?>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var name = request.Username.Trim();
            var taken = await _dbContext.Users
                .AnyAsync(u => u.username.ToLower() == name.ToLower(), cancellationToken);
            if (taken)
            {
                return result.AddPropertyError("Username", "This username is already taken.");
            }

            var user = new User
            {
                username = name,
                password = PasswordHelper.Hash(request.Password),
                IsAdmin = false   // registreerija ei saa ennast adminiks teha
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = user.id;
            return result;
        }
    }
}
