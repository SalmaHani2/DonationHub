using System.ComponentModel.DataAnnotations;

namespace DonationHub.Application.Features.Caching.Options;

public class CacheOptions
{
    public const string SectionName = "Cache";

    [Range(1, 1440)]
    public int CategoriesExpirationMinutes { get; set; } = 30;

    [Range(1, 1440)]
    public int CampaignListExpirationMinutes { get; set; } = 5;

    [Range(1, 1440)]
    public int SuccessStoriesExpirationMinutes { get; set; } = 5;

    [Range(1, 1440)]
    public int CampaignDetailsAbsoluteExpirationMinutes { get; set; } = 30;

    [Range(1, 1440)]
    public int CampaignDetailsSlidingExpirationMinutes { get; set; } = 5;
}