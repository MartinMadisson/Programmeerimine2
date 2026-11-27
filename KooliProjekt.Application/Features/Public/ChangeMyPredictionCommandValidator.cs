using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeMyPredictionCommandValidator : AbstractValidator<ChangeMyPredictionCommand>
    {
        private const int MaxScore = 20;

        public ChangeMyPredictionCommandValidator()
        {
            RuleFor(x => x.PredictionId).GreaterThanOrEqualTo(1).WithMessage("PredictionId must be greater than or equal to 1.");
            RuleFor(x => x.Team1Score).InclusiveBetween(0, MaxScore).WithMessage($"Team1Score must be between 0 and {MaxScore}.");
            RuleFor(x => x.Team2Score).InclusiveBetween(0, MaxScore).WithMessage($"Team2Score must be between 0 and {MaxScore}.");
        }
    }
}
