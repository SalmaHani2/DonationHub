using DonationHub.Application.Common;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Query.GetSuccessStories;

public class GetSuccessStoriesQueryHandler
    : IRequestHandler<GetSuccessStoriesQuery, Result<PagedList<CampaignPublicDto>>>
{
    private readonly IUnitOfWorks _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public GetSuccessStoriesQueryHandler(
        IUnitOfWorks unitOfWork,
        TimeProvider timeProvider)
    {
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<Result<PagedList<CampaignPublicDto>>> Handle(
        GetSuccessStoriesQuery request,
        CancellationToken cancellationToken)
    {
        var campaigns = await _unitOfWork.Repository<Campaign>()
            .GetPagedAsync(
                request.Page,
                request.PageSize,
                cancellationToken,
                c => c.Status == CampaignStatus.Completed,
                q => q.OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id));

        var items = campaigns.Items
            .Select(c => CampaignMapper.ToPublicDto(
                c,
                request.Language,
                _timeProvider))
            .ToList();

        var result = new PagedList<CampaignPublicDto>(
            items,
            campaigns.TotalCount,
            campaigns.Page,
            campaigns.PageSize);

        return Result<PagedList<CampaignPublicDto>>.Success(result);
    }
}