using DonationHub.Application.Common;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Donation.DTOs;
using MediatR;

public record GetAllDonationsQuery(
    string? Status,
    Guid? CampaignId,
    Guid? DonorId,
    DateTime? From,
    DateTime? To,
    int Page = 1,
    int PageSize = 20
) : IRequest<Result<PagedList<AdminDonationDto>>>;