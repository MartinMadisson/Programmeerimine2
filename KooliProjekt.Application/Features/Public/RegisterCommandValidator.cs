using FluentValidation;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.Username)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Username is required.")
                .MaximumLength(50).WithMessage("Username must not exceed 50 characters.")
                .MustAsync(async (name, ct) =>
                    !await dbContext.Users.AnyAsync(u => u.username.ToLower() == name.Trim().ToLower(), ct))
                .WithMessage("This username is already taken.");

            RuleFor(x => x.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters.")
                .MaximumLength(100).WithMessage("Password must not exceed 100 characters.")
                .Must((command, password) =>
                    !string.Equals(command.Username?.Trim(), password.Trim(), System.StringComparison.OrdinalIgnoreCase))
                .WithMessage("Password must not be the same as the username.");
        }
    }
}
