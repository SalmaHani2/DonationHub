using DonationHub.Application.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Command.DeleteCampaign;

public record DeleteCampaignCommand(
    Guid Id,
    Guid UserId,
    bool IsAdmin
) : IRequest<Result>;