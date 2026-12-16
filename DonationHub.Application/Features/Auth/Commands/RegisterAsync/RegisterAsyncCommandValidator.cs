using FluentValidation;

namespace DonationHub.Application.Features.Auth.Commands.RegisterAsync;

public class RegisterAsyncCommandValidator
    : AbstractValidator<RegisterAsyncCommand>
{
    public RegisterAsyncCommandValidator()
    {
        RuleFor(x => x.Request.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches("[A-Z]")
            .Matches("[a-z]")
            .Matches("[0-9]")
            .WithErrorCode("Validation.Failed");
    }
}