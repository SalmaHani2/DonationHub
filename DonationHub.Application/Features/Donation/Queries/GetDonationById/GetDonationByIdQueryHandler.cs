using DonationHub.Application.Common;
using DonationHub.Application.Common.Errors;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Donation.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Donation.Queries.GetDonationById;

public class GetDonationByIdQueryHandler
    : IRequestHandler<GetDonationByIdQuery, Result<DonationResponseDto>>
{
    private readonly IUnitOfWorks _unitOfWork;

    public GetDonationByIdQueryHandler(IUnitOfWorks unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<DonationResponseDto>> Handle(
        GetDonationByIdQuery request,
        CancellationToken cancellationToken)
    {
        var donation = await _unitOfWork
            .Repository<DonationHub.Domain.Entities.Donation>()
            .GetByIdAsync(request.Id, cancellationToken);

        if (donation == null)
        {
            return Result<DonationResponseDto>.Failure(
                ErrorCatalog.Donation.NotFound);
        }

        if (!request.IsAdmin &&
            donation.DonorUserId != request.UserId)
        {
            return Result<DonationResponseDto>.Failure(
                ErrorCatalog.Donation.NotFound);
        }

        var response = new DonationResponseDto
        {
            Id = donation.Id,
            CampaignId = donation.CampaignId,
            Amount = donation.Amount.Amount,
            Status = donation.Status.ToString(),
            CreatedAt = donation.CreatedAt
        };

        return Result<DonationResponseDto>.Success(response);
    }
}