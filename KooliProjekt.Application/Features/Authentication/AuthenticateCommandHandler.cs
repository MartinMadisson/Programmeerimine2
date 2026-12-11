using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Authentication.Jwt;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Authentication
{
    public class AuthenticateCommandHandler : IRequestHandler<AuthenticateCommand, OperationResult<string>>
    {
        private const string InvalidCredentialsError = "Invalid username or password.";

        private readonly IUserRepository _userRepository;
        private readonly JwtTokenBuilder _tokenBuilder;

        public AuthenticateCommandHandler(IUserRepository userRepository, JwtTokenBuilder tokenBuilder)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _tokenBuilder = tokenBuilder ?? throw new ArgumentNullException(nameof(tokenBuilder));
        }

        public async Task<OperationResult<string>> Handle(AuthenticateCommand request, CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var response = new OperationResult<string>();

            var user = await _userRepository.GetByUsernameAsync(request.UserName);

            // Sama veateade nii vale kasutajanime kui vale parooli korral
            if (user == null || !PasswordHelper.Verify(request.Password, user.password))
            {
                response.AddError(InvalidCredentialsError);

                return response;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.id.ToString()),
                new Claim(ClaimTypes.Name, user.username)
            };

            // Ülesanne 11: administraatoril on lisaks Role claim väärtusega "Admin"
            if (user.IsAdmin)
            {
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            }

            response.Value = _tokenBuilder.GenerateToken(claims.ToArray());

            return response;
        }
    }
}
