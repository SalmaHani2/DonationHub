using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.Command.DeleteCampaign;

public class DeleteCampaignCommandValidator
    : AbstractValidator<DeleteCampaignCommand>
{
    public DeleteCampaignCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Campaign ID is required.");
    }
}
