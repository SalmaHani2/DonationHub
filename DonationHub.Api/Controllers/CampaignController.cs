
using Asp.Versioning;
using DonationHub.Api.Authorization;
using DonationHub.Application.Common;
using DonationHub.Application.Common.Errors;
using DonationHub.Application.Features.Campaigns.Command.CreateCampaign;
using DonationHub.Application.Features.Campaigns.Command.DeleteCampaign;
using DonationHub.Application.Features.Campaigns.Command.UpdateCampaign;
using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Application.Features.Campaigns.Queries.GetMyCampaigns;
using DonationHub.Application.Features.Campaigns.Query.GetCampaignById;
using DonationHub.Application.Features.Campaigns.Query.GetCampaigns;
using DonationHub.Application.Features.Campaigns.Query.GetSuccessStories;
using DonationHub.Application.Features.Donation.Commands.CreateDonation;
using DonationHub.Application.Features.Donation.DTOs;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DonationHub.Api.Controllers;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/campaigns")]
public class CampaignsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAuthorizationService _authorizationService;
    private readonly IUnitOfWorks _unitOfWork;

    public CampaignsController(IMediator mediator,  IAuthorizationService authorizationService,   IUnitOfWorks unitOfWork)
    {
        _mediator = mediator;
        _authorizationService = authorizationService;
        _unitOfWork = unitOfWork;
    }

    private string GetLanguage()
    {
        var language = Request.Headers.AcceptLanguage
            .ToString()
            .Split(',')
            .FirstOrDefault()?
            .Split(';')
            .FirstOrDefault()?
            .Trim();

        return language?.Equals(
            "ar",
            StringComparison.OrdinalIgnoreCase) == true
                ? "ar"
                : "en";
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetCampaigns([FromQuery] int page = 1, [FromQuery] int pageSize = 20,     [FromQuery] string? search = null,    [FromQuery] Guid? categoryId = null,      [FromQuery] CampaignStatus? status = null,    [FromQuery] string? sortBy = "createdAt",    [FromQuery] string? sortDirection = "desc",   CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetCampaignsQuery(
                GetLanguage(),
                page,
                pageSize,
                search,
                categoryId,
                status,
                sortBy,
                sortDirection),
            cancellationToken);

        if (!result.IsSuccess)
            return HandleError(result.Error, result.ValidationErrors);

        return Ok(result.Value);
    }
    [HttpGet("success-stories")]
    [AllowAnonymous]
    public async Task<IActionResult> GetSuccessStories([FromQuery] int page = 1,[FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetSuccessStoriesQuery(GetLanguage(), page, pageSize),
            cancellationToken);

        if (!result.IsSuccess)
            return HandleError(result.Error, result.ValidationErrors);

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCampaignById( Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetCampaignByIdQuery(id, GetLanguage()),
            cancellationToken);

        if (!result.IsSuccess)
            return HandleError(result.Error, result.ValidationErrors);

        return Ok(result.Value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,CampaignManager")]
    public async Task<IActionResult> CreateCampaign( [FromBody] CreateCampaignDto dto, CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await _mediator.Send(
            new CreateCampaignCommand(dto, userId),
            cancellationToken);

        if (!result.IsSuccess)
            return HandleError(result.Error, result.ValidationErrors);

        return CreatedAtAction(
            nameof(GetCampaignById),
            new { id = result.Value!.Id },
            result.Value);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,CampaignManager")]
    public async Task<IActionResult> UpdateCampaign( Guid id,   [FromBody] UpdateCampaignDto dto,     CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var campaign = await _unitOfWork.Repository<Campaign>()
            .GetByIdAsync(id, cancellationToken);

        if (campaign == null)
            return HandleError(ErrorCatalog.Campaign.NotFound);

        var authorizationResult = await _authorizationService.AuthorizeAsync(
            User,
            campaign,
            new CampaignOwnershipRequirement());

        if (!authorizationResult.Succeeded)
            return HandleError(ErrorCatalog.Campaign.NotFound);

        var result = await _mediator.Send(
            new UpdateCampaignCommand(id, dto, User),
            cancellationToken);

        if (!result.IsSuccess)
            return HandleError(result.Error, result.ValidationErrors);

        return Ok(result.Value);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin,CampaignManager")]
    public async Task<IActionResult> DeleteCampaign( Guid id, CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var campaign = await _unitOfWork.Repository<Campaign>()
            .GetByIdAsync(id, cancellationToken);

        if (campaign == null)
            return HandleError(ErrorCatalog.Campaign.NotFound);

        var authorizationResult = await _authorizationService.AuthorizeAsync(
            User,
            campaign,
            new CampaignOwnershipRequirement());

        if (!authorizationResult.Succeeded)
            return HandleError(ErrorCatalog.Campaign.NotFound);

        var isAdmin = User.IsInRole("Admin");

        var result = await _mediator.Send(
            new DeleteCampaignCommand(id, userId, isAdmin),
            cancellationToken);

        if (!result.IsSuccess)
            return HandleError(result.Error, result.ValidationErrors);

        return NoContent();
    }

    [HttpGet("mine")]
    [Authorize(Roles = "Admin,CampaignManager")]
    public async Task<IActionResult> GetMyCampaigns(  [FromQuery] int page = 1,   [FromQuery] int pageSize = 20,   CancellationToken cancellationToken = default)
    {
        var userIdValue = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await _mediator.Send(
            new GetMyCampaignsQuery(userId, page, pageSize),
            cancellationToken);

        if (!result.IsSuccess)
            return HandleError(result.Error, result.ValidationErrors);

        return Ok(result.Value);
    }

    [HttpPost("{campaignId:guid}/donations")]
    [Authorize]
    public async Task<IActionResult> CreateDonation( Guid campaignId, [FromBody] CreateDonationDto dto, CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await _mediator.Send(
            new CreateDonationCommand(
                campaignId,
                userId,
                dto.Amount),
            cancellationToken);

        if (!result.IsSuccess)
            return HandleError(result.Error, result.ValidationErrors);

        return Created(
            $"/api/v1/donations/{result.Value!.Id}",
            result.Value);
    }

    private IActionResult HandleError(Error? error,Dictionary<string, string[]>? validationErrors = null)
    {
        if (error is null)
            return StatusCode(StatusCodes.Status500InternalServerError);

        var statusCode = error.Type.ToStatusCode();

        var problem = new ProblemDetails
        {
            Type = $"https://httpstatuses.io/{statusCode}",
            Title = error.Message,
            Status = statusCode
        };

        problem.Extensions["code"] = error.Code;
        problem.Extensions["traceId"] = HttpContext.TraceIdentifier;

        if (validationErrors is not null)
            problem.Extensions["errors"] = validationErrors;

        return new ObjectResult(problem)
        {
            StatusCode = statusCode,
            ContentTypes = { "application/problem+json" }
        };
    }
}
