using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Donation.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Donation.Queries.GetDonationById;

public record GetDonationByIdQuery(
    Guid Id,
    Guid UserId,
    bool IsAdmin
) : IRequest<Result<DonationResponseDto>>;