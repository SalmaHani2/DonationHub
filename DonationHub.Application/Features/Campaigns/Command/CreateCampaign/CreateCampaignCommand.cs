using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Campaigns.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Command.CreateCampaign;

public record CreateCampaignCommand(
    CreateCampaignDto Campaign,
    Guid CreatedByUserId
) : IRequest<Result<CampaignAdminDto>>;