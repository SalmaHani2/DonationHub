namespace DonationHub.Application.Features.Donations.DTOs;

public class DonationResponse
{
    public Guid Id { get; set; }

    public Guid CampaignId { get; set; }

    public Guid DonorUserId { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
