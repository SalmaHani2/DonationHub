using DonationHub.Application.Common;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Domain.Enums;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Query.GetCampaigns;

public record GetCampaignsQuery(
    string Language,
    int Page = 1,
    int PageSize = 20,
    string? Search = null,
    Guid? CategoryId = null,
    CampaignStatus? Status = null,
    string? SortBy = "createdAt",
    string? SortDirection = "desc"
) : IRequest<Result<PagedList<CampaignPublicDto>>>;