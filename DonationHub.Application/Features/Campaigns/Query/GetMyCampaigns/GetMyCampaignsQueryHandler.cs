using DonationHub.Application.Common;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Domain.Entities;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Queries.GetMyCampaigns;

public class GetMyCampaignsQueryHandler
    : IRequestHandler<GetMyCampaignsQuery, Result<PagedList<CampaignAdminDto>>>
{
    private readonly IUnitOfWorks _unitOfWork;

    public GetMyCampaignsQueryHandler(IUnitOfWorks unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PagedList<CampaignAdminDto>>> Handle(
        GetMyCampaignsQuery request,
        CancellationToken cancellationToken)
    {
        var campaigns = await _unitOfWork.Repository<Campaign>()
            .GetPagedAsync(
                request.Page,
                request.PageSize,
                cancellationToken,
                c => c.CreatedByUserId == request.UserId,
                q => q.OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id));

        var items = campaigns.Items
            .Select(c => CampaignMapper.ToAdminDto(c))
            .ToList();

        var result = new PagedList<CampaignAdminDto>(
            items,
            campaigns.TotalCount,
            campaigns.Page,
            campaigns.PageSize);

        return Result<PagedList<CampaignAdminDto>>.Success(result);
    }
}