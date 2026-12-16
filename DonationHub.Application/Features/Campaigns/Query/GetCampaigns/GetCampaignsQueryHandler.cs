using DonationHub.Application.Common;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Query.GetCampaigns;

public class GetCampaignsQueryHandler
    : IRequestHandler<GetCampaignsQuery, Result<PagedList<CampaignPublicDto>>>
{
    private readonly IUnitOfWorks _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public GetCampaignsQueryHandler(
        IUnitOfWorks unitOfWork,
        TimeProvider timeProvider)
    {
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<Result<PagedList<CampaignPublicDto>>> Handle(
        GetCampaignsQuery request,
        CancellationToken cancellationToken)
    {
        var search = request.Search?.Trim();
        var hasSearch = !string.IsNullOrWhiteSpace(search);
        var isArabic = request.Language == "ar";

        // Preserve the previous behavior: Active is the default status.
        var status = request.Status ?? CampaignStatus.Active;

        Func<IQueryable<Campaign>, IOrderedQueryable<Campaign>> orderBy =
            (request.SortBy?.Trim().ToLowerInvariant(),
             request.SortDirection?.Trim().ToLowerInvariant()) switch
            {
                ("enddate", "asc") =>
                    q => q.OrderBy(c => c.EndDate).ThenBy(c => c.Id),

                ("enddate", "desc") =>
                    q => q.OrderByDescending(c => c.EndDate).ThenBy(c => c.Id),

                ("raisedamount", "asc") =>
                    q => q.OrderBy(c => c.RaisedAmount.Amount).ThenBy(c => c.Id),

                ("raisedamount", "desc") =>
                    q => q.OrderByDescending(c => c.RaisedAmount.Amount).ThenBy(c => c.Id),

                ("createdat", "asc") =>
                    q => q.OrderBy(c => c.CreatedAt).ThenBy(c => c.Id),

                ("createdat", "desc") =>
                    q => q.OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id),

                _ =>
                    q => q.OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id)
            };

        var campaigns = await _unitOfWork.Repository<Campaign>()
            .GetPagedAsync(
                request.Page,
                request.PageSize,
                cancellationToken,
                c =>
                    c.Status == status &&
                    (!request.CategoryId.HasValue ||
                     c.CategoryId == request.CategoryId.Value) &&
                    (!hasSearch ||
                     (isArabic ? c.TitleAr : c.TitleEn).Contains(search!)),
                orderBy);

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