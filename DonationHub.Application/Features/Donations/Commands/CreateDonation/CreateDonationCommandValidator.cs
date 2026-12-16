using FluentValidation;

namespace DonationHub.Application.Features.Donations.Commands.CreateDonation;

public class CreateDonationCommandValidator
    : AbstractValidator<CreateDonationCommand>
{
    public CreateDonationCommandValidator()
    {
        RuleFor(x => x.CampaignId)
            .NotEmpty();

        RuleFor(x => x.DonorUserId)
            .NotEmpty();

        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithErrorCode("Donation.AmountOutOfRange");
    }
}
