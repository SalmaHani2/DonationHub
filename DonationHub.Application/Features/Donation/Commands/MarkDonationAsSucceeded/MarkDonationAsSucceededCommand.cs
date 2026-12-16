using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Donation.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Donation.Commands;

public record MarkDonationAsSucceededCommand(Guid Id)
    : IRequest<Result<DonationResponseDto>>;