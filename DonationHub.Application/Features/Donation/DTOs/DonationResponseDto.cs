namespace DonationHub.Application.Features.Donation.DTOs;

public class DonationResponseDto
{
    public Guid Id { get; set; }
    public Guid CampaignId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}