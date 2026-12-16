
using Asp.Versioning;
using DonationHub.Application.Features.Donation.Commands;
using DonationHub.Application.Features.Donation.Queries.GetDonationById;
using DonationHub.Application.Features.Donation.Queries.GetMyDonations;
using DonationHub.Application.Features.Donations.Commands.CreateDonation;
using DonationHub.Application.Features.Donations.DTOs;
using DonationHub.Domain.Roles;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace DonationHub.Api.Controllers;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/campaigns/{campaignId:guid}/donations")]
public class DonationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public DonationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Admin},{Roles.CampaignManager},{Roles.Donor}")]
    [EnableRateLimiting("donations")]
    public async Task<IActionResult> CreateDonation(
        Guid campaignId,
        [FromBody] CreateDonationRequest request,
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await _mediator.Send(
            new CreateDonationCommand(campaignId, userId, request.Amount),
            cancellationToken);

        if (!result.IsSuccess)
            return HandleError(result.Error, result.ValidationErrors);

        return Created(
            $"/api/v1/campaigns/{campaignId}/donations/{result.Value!.Id}",
            result.Value);
    }

    [HttpGet("/api/v1/donations/{id:guid}")]
    [Authorize]
    public async Task<IActionResult> GetDonationById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var isAdmin = User.IsInRole("Admin");

        var result = await _mediator.Send(
            new GetDonationByIdQuery(id, userId, isAdmin),
            cancellationToken);

        if (!result.IsSuccess)
            return HandleError(result.Error, result.ValidationErrors);

        return Ok(result.Value);
    }

    [HttpGet("/api/v1/donations/mine")]
    [Authorize]
    public async Task<IActionResult> GetMyDonations(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var userIdValue = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var language = Request.Headers.AcceptLanguage
            .ToString()
            .Split(',')
            .FirstOrDefault()?
            .Split(';')
            .FirstOrDefault()?
            .Trim();

        language = language?.Equals(
            "ar",
            StringComparison.OrdinalIgnoreCase) == true
                ? "ar"
                : "en";

        var result = await _mediator.Send(
            new GetMyDonationsQuery(userId, language, page, pageSize),
            cancellationToken);

        if (!result.IsSuccess)
            return HandleError(result.Error, result.ValidationErrors);

        return Ok(result.Value);
    }

    [HttpPost("/api/v1/admin/donations/{id:guid}/mark-succeeded")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> MarkDonationAsSucceeded(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new MarkDonationAsSucceededCommand(id),
            cancellationToken);

        if (!result.IsSuccess)
        {
            if (result.Error!.Code == "Donation.NotFound")
                return NotFound(result.Error);

            if (result.Error.Code == "Donation.InvalidState")
                return Conflict(result.Error);

            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }
    [HttpGet("/api/v1/admin/donations")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllDonations(
        [FromQuery] string? status,
        [FromQuery] Guid? campaignId,
        [FromQuery] Guid? donorId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetAllDonationsQuery(
                status, campaignId, donorId, from, to, page, pageSize),
            cancellationToken);

        if (!result.IsSuccess)
            return HandleError(result.Error, result.ValidationErrors);

        return Ok(result.Value);
    }
    private IActionResult HandleError(  Application.Common.Errors.Error? error,      Dictionary<string, string[]>? validationErrors = null)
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
