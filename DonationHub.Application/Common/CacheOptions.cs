using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common
{
    public class CacheOptions
    {
        public const string SectionName = "Cache";

        public int CategoriesExpirationMinutes { get; set; } = 30;

        public int CampaignsExpirationMinutes { get; set; } = 5;

        public int CampaignDetailsSlidingExpirationMinutes { get; set; } = 5;

        public int CampaignDetailsAbsoluteExpirationMinutes { get; set; } = 30;

        public int SuccessStoriesExpirationMinutes { get; set; } = 10;
    }
}
