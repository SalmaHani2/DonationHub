using DonationHub.Application.Common;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Donation.DTOs;
using DonationHub.Domain.Entities;
using MediatR;

namespace DonationHub.Application.Features.Donation.Queries.GetMyDonations;

public class GetMyDonationsQueryHandler
    : IRequestHandler<GetMyDonationsQuery, Result<PagedList<MyDonationDto>>>
{
    private readonly IUnitOfWorks _unitOfWork;

    public GetMyDonationsQueryHandler(IUnitOfWorks unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PagedList<MyDonationDto>>> Handle(
        GetMyDonationsQuery request,
        CancellationToken cancellationToken)
    {
        var donations = await _unitOfWork
            .Repository<DonationHub.Domain.Entities.Donation>()
            .GetPagedAsync(
                request.Page,
                request.PageSize,
                cancellationToken,
                d => d.DonorUserId == request.UserId,
                q => q.OrderByDescending(d => d.CreatedAt).ThenBy(d => d.Id),
                d => d.Campaign);

        var items = donations.Items
            .Select(d => new MyDonationDto
            {
                Id = d.Id,
                Amount = d.Amount.Amount,
                Date = d.CreatedAt,
                Status = d.Status.ToString(),
                CampaignTitle = request.Language == "ar"
                    ? d.Campaign.TitleAr
                    : d.Campaign.TitleEn
            })
            .ToList();

        var result = new PagedList<MyDonationDto>(
            items,
            donations.TotalCount,
            donations.Page,
            donations.PageSize);

        return Result<PagedList<MyDonationDto>>.Success(result);
    }
}