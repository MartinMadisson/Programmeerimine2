using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyProfileQueryHandler : IRequestHandler<MyProfileQuery, OperationResult<PublicProfileDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPredictionRepository _predictionRepository;
        private readonly IUserProvider _userProvider;

        public MyProfileQueryHandler(IUserRepository userRepository,
            IPredictionRepository predictionRepository,
            IUserProvider userProvider)
        {
            _userRepository = userRepository;
            _predictionRepository = predictionRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PublicProfileDto>> Handle(MyProfileQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PublicProfileDto>();
            var userId = _userProvider.UserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }
            var myId = userId.Value;

            var user = await _userRepository.GetByIdAsync(myId);
            if (user == null)
            {
                return result;
            }

            var predictions = await _predictionRepository.ListByUserAsync(myId);

            result.Value = new PublicProfileDto
            {
                Id = user.id,
                Username = user.username,
                IsAdmin = user.IsAdmin,
                PredictionsCount = predictions.Count,
                TotalPoints = predictions.Sum(p => p.Points)
            };

            return result;
        }
    }
}
