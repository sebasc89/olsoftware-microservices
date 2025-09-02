using FluentValidation;
using Shared.Common.Extensions;
using User.Application.Commands;
using User.Domain.Constants;

namespace User.Application.Validators
{
    public class RegisterUserValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage(UserConstants.ValidationMessages.UsernameRequired)
                .MinimumLength(3).WithMessage("Username must be at least 3 characters")
                .MaximumLength(50).WithMessage("Username cannot exceed 50 characters")
                .Matches(@"^[a-zA-Z0-9_]+$").WithMessage("Username can only contain letters, numbers and underscore");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(UserConstants.ValidationMessages.EmailRequired)
                .Must(x => x.IsValidEmail()).WithMessage(UserConstants.ValidationMessages.EmailInvalid);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(UserConstants.ValidationMessages.PasswordRequired)
                .MinimumLength(8).WithMessage("Password must be at least 8 characters")
                .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter")
                .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter")
                .Matches(@"[0-9]").WithMessage("Password must contain at least one number")
                .Matches(@"[\W_]").WithMessage("Password must contain at least one special character");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage(UserConstants.ValidationMessages.FirstNameRequired)
                .MaximumLength(100).WithMessage("First name cannot exceed 100 characters");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage(UserConstants.ValidationMessages.LastNameRequired)
                .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters");
        }
    }
}