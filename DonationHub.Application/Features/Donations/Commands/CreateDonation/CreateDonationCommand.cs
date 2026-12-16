using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Donations.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Donations.Commands.CreateDonation;

public record CreateDonationCommand(
    Guid CampaignId,
    Guid DonorUserId,
    decimal Amount
) : IRequest<Result<DonationResponse>>;
