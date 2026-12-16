
namespace DonationHub.Api.Options;

public class RateLimitOptions
{
    public const string SectionName = "RateLimit";

    public RateLimitPolicyOptions Global { get; set; } = new()
    {
        PermitLimit = 100,
        WindowMinutes = 1
    };

    public RateLimitPolicyOptions Auth { get; set; } = new()
    {
        PermitLimit = 10,
        WindowMinutes = 1
    };

    public RateLimitPolicyOptions Donations { get; set; } = new()
    {
        PermitLimit = 20,
        WindowMinutes = 1
    };
}

public class RateLimitPolicyOptions
{
    public int PermitLimit { get; set; }

    public int WindowMinutes { get; set; }
}
