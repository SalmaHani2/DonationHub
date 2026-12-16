using DonationHub.Application.Common;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Donation.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Donation.Queries.GetMyDonations;

public record GetMyDonationsQuery(
    Guid UserId,
    string Language,
    int Page = 1,
    int PageSize = 20
) : IRequest<Result<PagedList<MyDonationDto>>>;