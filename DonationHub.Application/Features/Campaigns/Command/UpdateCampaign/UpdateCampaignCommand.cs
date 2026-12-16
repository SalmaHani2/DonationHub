using System.Security.Claims;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Campaigns.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Command.UpdateCampaign;

public record UpdateCampaignCommand(
    Guid Id,
    UpdateCampaignDto Campaign,
    ClaimsPrincipal User
) : IRequest<Result<CampaignAdminDto>>;