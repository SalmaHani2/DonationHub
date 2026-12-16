using DonationHub.Application;
using DonationHub.Application.Localization;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Campaigns.Command.CreateCampaign;

public class CreateCampaignCommandValidator
    : AbstractValidator<CreateCampaignCommand>
{
    public CreateCampaignCommandValidator(
        TimeProvider timeProvider,
        IStringLocalizer<SharedResource> localizer)
    {
        RuleFor(x => x.Campaign.TitleAr)
            .NotEmpty()
            .WithMessage(localizer["Validation.Required"].Value)
            .MaximumLength(200)
            .WithMessage(localizer["Validation.MaxLength", 200].Value);

        RuleFor(x => x.Campaign.TitleEn)
            .NotEmpty()
            .WithMessage(localizer["Validation.Required"].Value)
            .MaximumLength(200)
            .WithMessage(localizer["Validation.MaxLength", 200].Value);

        RuleFor(x => x.Campaign.DescriptionAr)
            .NotEmpty()
            .WithMessage(localizer["Validation.Required"].Value);

        RuleFor(x => x.Campaign.DescriptionEn)
            .NotEmpty()
            .WithMessage(localizer["Validation.Required"].Value);

        RuleFor(x => x.Campaign.GoalAmount)
            .GreaterThan(0)
            .WithErrorCode("Validation.Failed");

        RuleFor(x => x.Campaign.CategoryId)
            .NotEmpty();

        RuleFor(x => x.Campaign.EndDate)
            .Must(date => date > timeProvider.GetUtcNow().UtcDateTime)
            .WithErrorCode("Campaign.EndDateInPast");
    }
}