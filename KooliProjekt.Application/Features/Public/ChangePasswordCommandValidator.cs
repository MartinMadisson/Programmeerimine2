using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordCommandValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("CurrentPassword is required.");

            RuleFor(x => x.NewPassword)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("NewPassword is required.")
                .MinimumLength(6).WithMessage("NewPassword must be at least 6 characters.")
                .MaximumLength(100).WithMessage("NewPassword must not exceed 100 characters.")
                .Must((command, newPassword) => newPassword != command.CurrentPassword)
                .WithMessage("NewPassword must be different from the current password.");
        }
    }
}
