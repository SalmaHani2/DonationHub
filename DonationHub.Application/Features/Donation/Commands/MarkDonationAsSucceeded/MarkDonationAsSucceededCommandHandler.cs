
using DonationHub.Application.Abstractions.Payments;
using DonationHub.Application.Common;
using DonationHub.Application.Common.Errors;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Donation.DTOs;
using DonationHub.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;
using DonationEntity = DonationHub.Domain.Entities.Donation;
using CampaignEntity = DonationHub.Domain.Entities.Campaign;

namespace DonationHub.Application.Features.Donation.Commands;

public class MarkDonationAsSucceededCommandHandler
    : IRequestHandler<MarkDonationAsSucceededCommand, Result<DonationResponseDto>>
{
    private readonly IUnitOfWorks _unitOfWorks;
    private readonly TimeProvider _timeProvider;
    private readonly IReceiptNumberGenerator _receiptNumberGenerator;
    private readonly ILogger<MarkDonationAsSucceededCommandHandler> _logger;

    public MarkDonationAsSucceededCommandHandler(
        IUnitOfWorks unitOfWorks,
        TimeProvider timeProvider,
        IReceiptNumberGenerator receiptNumberGenerator,
        ILogger<MarkDonationAsSucceededCommandHandler> logger)
    {
        _unitOfWorks = unitOfWorks;
        _timeProvider = timeProvider;
        _receiptNumberGenerator = receiptNumberGenerator;
        _logger = logger;
    }

    public async Task<Result<DonationResponseDto>> Handle(
        MarkDonationAsSucceededCommand request,
        CancellationToken cancellationToken)
    {
        var donation = await _unitOfWorks.Repository<DonationEntity>()
            .GetByIdAsync(request.Id, cancellationToken);

        if (donation is null)
            return Result<DonationResponseDto>.Failure(
                ErrorCatalog.Donation.NotFound);

        if (donation.Status != DonationStatus.Pending)
        {
            return Result<DonationResponseDto>.Failure(
                new Error(
                    "Donation.InvalidState",
                    "Only pending donations can be marked as succeeded.",
                    ErrorType.Conflict));
        }

        var campaign = await _unitOfWorks.Repository<CampaignEntity>()
            .GetByIdAsync(donation.CampaignId, cancellationToken);

        if (campaign is null)
            return Result<DonationResponseDto>.Failure(
                ErrorCatalog.Campaign.NotFound);

        var currentTime = _timeProvider.GetUtcNow().UtcDateTime;

        var receiptNumber = await _receiptNumberGenerator.GenerateAsync(
            currentTime.Year,
            cancellationToken);

        if (campaign.Status == CampaignStatus.Expired ||
            campaign.Status == CampaignStatus.Completed)
        {
            _logger.LogWarning(
                "Late payment accepted. Donation {DonationId} succeeded after campaign {CampaignId} expired or completed.",
                donation.Id,
                campaign.Id);
        }

        var donationResult = donation.MarkAsSucceeded(currentTime, receiptNumber);

        if (!donationResult.IsSuccess)
            return Result<DonationResponseDto>.Failure(donationResult.Error!);

        const int maxAttempts = 3;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            var campaignResult = campaign.AddSucceededDonation(donation.Amount);

            if (!campaignResult.IsSuccess)
                return Result<DonationResponseDto>.Failure(campaignResult.Error!);

            if (await _unitOfWorks.TrySaveChangesAsync(cancellationToken))
                break;

            if (attempt == maxAttempts)
            {
                return Result<DonationResponseDto>.Failure(
                    new Error(
                        "Campaign.ConcurrencyConflict",
                        "The donation could not be completed because the campaign was updated concurrently.",
                        ErrorType.Conflict));
            }

            await _unitOfWorks.Repository<CampaignEntity>()
                .ReloadAsync(campaign, cancellationToken);

            await _unitOfWorks.Repository<DonationEntity>()
                .ReloadAsync(donation, cancellationToken);

            if (donation.Status != DonationStatus.Pending)
            {
                if (donation.Status == DonationStatus.Succeeded)
                {
                    return Result<DonationResponseDto>.Success(
                        new DonationResponseDto
                        {
                            Id = donation.Id,
                            CampaignId = donation.CampaignId,
                            Amount = donation.Amount.Amount,
                            Status = donation.Status.ToString(),
                            CreatedAt = donation.CreatedAt
                        });
                }

                return Result<DonationResponseDto>.Failure(
                    new Error(
                        "Donation.InvalidState",
                        "Only pending donations can be marked as succeeded.",
                        ErrorType.Conflict));
            }

            donationResult = donation.MarkAsSucceeded(currentTime, receiptNumber);
            if (!donationResult.IsSuccess)
                return Result<DonationResponseDto>.Failure(donationResult.Error!);
        }

        return Result<DonationResponseDto>.Success(
            new DonationResponseDto
            {
                Id = donation.Id,
                CampaignId = donation.CampaignId,
                Amount = donation.Amount.Amount,
                Status = donation.Status.ToString(),
                CreatedAt = donation.CreatedAt
            });
    }
}
