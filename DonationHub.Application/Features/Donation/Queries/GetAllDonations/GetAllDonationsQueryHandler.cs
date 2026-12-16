using DonationHub.Application.Common;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Donation.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Donation.Queries.GetAllDonations;

public class GetAllDonationsQueryHandler
    : IRequestHandler<GetAllDonationsQuery, Result<PagedList<AdminDonationDto>>>
{
    private readonly IUnitOfWorks _unitOfWork;

    public GetAllDonationsQueryHandler(IUnitOfWorks unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PagedList<AdminDonationDto>>> Handle(
        GetAllDonationsQuery request,
        CancellationToken cancellationToken)
    {
        var status = request.Status?.Trim();

        var donations = await _unitOfWork
            .Repository<Domain.Entities.Donation>()
            .GetPagedAsync(
                request.Page,
                request.PageSize,
                cancellationToken,
                d =>
                    (string.IsNullOrEmpty(status) ||
                     d.Status.ToString() == status) &&

                    (!request.CampaignId.HasValue ||
                     d.CampaignId == request.CampaignId.Value) &&

                    (!request.DonorId.HasValue ||
                     d.DonorUserId == request.DonorId.Value) &&

                    (!request.From.HasValue ||
                     d.CreatedAt >= request.From.Value) &&

                    (!request.To.HasValue ||
                     d.CreatedAt <= request.To.Value),

                q => q.OrderByDescending(d => d.CreatedAt)
                      .ThenBy(d => d.Id),

                d => d.Campaign
            );

        var items = donations.Items
            .Select(d => new AdminDonationDto
            {
                Id = d.Id,
                CampaignId = d.CampaignId,
                DonorUserId = d.DonorUserId,
                Amount = d.Amount.Amount,
                Status = d.Status.ToString(),
                CreatedAt = d.CreatedAt,
                CompletedAt = d.CompletedAt,
                CampaignTitleAr = d.Campaign.TitleAr,
                CampaignTitleEn = d.Campaign.TitleEn
            })
            .ToList();

        var result = new PagedList<AdminDonationDto>(
            items,
            donations.TotalCount,
            donations.Page,
            donations.PageSize);

        return Result<PagedList<AdminDonationDto>>.Success(result);
    }
}