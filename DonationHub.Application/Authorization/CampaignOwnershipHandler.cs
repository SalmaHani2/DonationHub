using System.Security.Claims;
using DonationHub.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

namespace DonationHub.Api.Authorization;

public class CampaignOwnershipHandler
    : AuthorizationHandler<CampaignOwnershipRequirement, Campaign>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CampaignOwnershipRequirement requirement,
        Campaign campaign)
    {
        // Admin can access all campaigns.
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        // CampaignManager can access only their own campaigns.
        var userIdValue = context.User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (Guid.TryParse(userIdValue, out var userId) &&
            campaign.CreatedByUserId == userId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}