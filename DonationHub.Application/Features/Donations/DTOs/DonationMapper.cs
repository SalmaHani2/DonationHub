using DonationEntity = DonationHub.Domain.Entities.Donation;

namespace DonationHub.Application.Features.Donations.DTOs;

public static class DonationMapper
{
    public static DonationResponse ToResponse(DonationEntity donation)
    {
        return new DonationResponse
        {
            Id = donation.Id,
            CampaignId = donation.CampaignId,
            DonorUserId = donation.DonorUserId,
            Amount = donation.Amount.Amount,
            Currency = donation.Amount.Currency,
            Status = donation.Status.ToString(),
            CreatedAt = donation.CreatedAt
        };
    }
}
