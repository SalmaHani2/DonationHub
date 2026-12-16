using DonationHub.Application.Common;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Campaigns.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Query.GetSuccessStories;

public record GetSuccessStoriesQuery(
    string Language,
    int Page = 1,
    int PageSize = 20
) : IRequest<Result<PagedList<CampaignPublicDto>>>;