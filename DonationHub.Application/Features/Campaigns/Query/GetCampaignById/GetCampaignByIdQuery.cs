using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Campaigns.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Query.GetCampaignById;

public record GetCampaignByIdQuery(Guid Id, string Language)
    : IRequest<Result<CampaignPublicDto>>;