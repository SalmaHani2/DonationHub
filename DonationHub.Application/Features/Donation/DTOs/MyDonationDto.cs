namespace DonationHub.Application.Features.Donation.DTOs;

public class MyDonationDto
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; } = string.Empty;
    public string CampaignTitle { get; set; } = string.Empty;
}