using DonationHub.Application.Common;
using DonationHub.Application.Common.Errors;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Donation.Options;
using DonationHub.Application.Features.Donations.DTOs;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Options;
using DonationEntity = DonationHub.Domain.Entities.Donation;

namespace DonationHub.Application.Features.Donations.Commands.CreateDonation;

public class CreateDonationCommandHandler
    : IRequestHandler<CreateDonationCommand, Result<DonationResponse>>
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

    public async Task<Result<DonationResponse>> Handle(
        CreateDonationCommand request,
        CancellationToken cancellationToken)
    {
        var campaign = await _unitOfWork.Repository<Campaign>()
            .GetByIdAsync(request.CampaignId, cancellationToken);

        if (campaign is null)
        {
            return Result<DonationResponse>.Failure(
                ErrorCatalog.Campaign.NotFound);
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;

        var canAccept = campaign.EnsureCanAcceptDonation(now);
        if (!canAccept.IsSuccess)
        {
            return Result<DonationResponse>.Failure(canAccept.Error!);
        }

        var amount = Money.Create(
            request.Amount,
            _donationOptions.DefaultCurrency);

        var donationResult = DonationEntity.Create(
            request.CampaignId,
            request.DonorUserId,
            amount,
            _donationOptions.MinAmount,
            _donationOptions.MaxAmount,
            now);

        if (!donationResult.IsSuccess)
        {
            return Result<DonationResponse>.Failure(donationResult.Error!);
        }

        var donation = donationResult.Value!;

        await _unitOfWork.Repository<DonationEntity>()
            .AddAsync(donation, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<DonationResponse>.Success(
            DonationMapper.ToResponse(donation));
    }
}
