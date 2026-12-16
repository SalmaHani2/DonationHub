using DonationHub.Application.Common;
using DonationHub.Application.Common.Errors;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Donation.DTOs;
using DonationHub.Application.Features.Donation.Options;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Options;

namespace DonationHub.Application.Features.Donation.Commands.CreateDonation;

public class CreateDonationCommandHandler
    : IRequestHandler<CreateDonationCommand, Result<DonationResponseDto>>
{
    private readonly IUnitOfWorks _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly DonationOptions _donationOptions;

    public CreateDonationCommandHandler(
        IUnitOfWorks unitOfWork,
        TimeProvider timeProvider,
        IOptions<DonationOptions> donationOptions)
    {
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
        _donationOptions = donationOptions.Value;
    }

    public async Task<Result<DonationResponseDto>> Handle(
        CreateDonationCommand request,
        CancellationToken cancellationToken)
    {
        var campaign = await _unitOfWork.Repository<Campaign>()
            .GetByIdAsync(request.CampaignId, cancellationToken);

        if (campaign == null)
        {
            return Result<DonationResponseDto>.Failure(
                ErrorCatalog.Campaign.NotFound);
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;

        var campaignResult = campaign.EnsureCanAcceptDonation(now);

        if (!campaignResult.IsSuccess)
        {
            return Result<DonationResponseDto>.Failure(
                campaignResult.Error!);
        }

        var donationResult = DonationHub.Domain.Entities.Donation.Create(
                request.CampaignId,
                request.DonorUserId,
                Money.Create(
                    request.Amount,
                    _donationOptions.DefaultCurrency),
                _donationOptions.MinAmount,
                _donationOptions.MaxAmount,
                now);

        if (!donationResult.IsSuccess)
        {
            return Result<DonationResponseDto>.Failure(
                donationResult.Error!);
        }

        var donation = donationResult.Value!;

        _unitOfWork.Repository<Domain.Entities.Donation>().AddAsync(donation, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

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