using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Donation.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Donation.Commands.CreateDonation;

public record CreateDonationCommand(
    Guid CampaignId,
    Guid DonorUserId,
    decimal Amount
) : IRequest<Result<DonationResponseDto>>;