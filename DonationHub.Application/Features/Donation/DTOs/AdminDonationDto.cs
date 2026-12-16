namespace DonationHub.Application.Features.Donation.DTOs;

public class AdminDonationDto
{
    public Guid Id { get; set; }
    public Guid CampaignId { get; set; }
    public Guid DonorUserId { get; set; }

    public decimal Amount { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public string CampaignTitleAr { get; set; } = string.Empty;
    public string CampaignTitleEn { get; set; } = string.Empty;
}