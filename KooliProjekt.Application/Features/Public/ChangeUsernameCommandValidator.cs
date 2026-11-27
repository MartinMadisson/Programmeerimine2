using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeUsernameCommandValidator : AbstractValidator<ChangeUsernameCommand>
    {
        public ChangeUsernameCommandValidator()
        {
            RuleFor(x => x.NewUsername)
                .NotEmpty().WithMessage("NewUsername is required.")
                .MaximumLength(50).WithMessage("NewUsername must not exceed 50 characters.");
        }
    }
}
