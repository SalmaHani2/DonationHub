using DonationHub.Application.Common;
using DonationHub.Application.Common.Errors;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace DonationHub.Application.Features.Campaigns.Command.UpdateCampaign;

public class UpdateCampaignCommandHandler
    : IRequestHandler<UpdateCampaignCommand, Result<CampaignAdminDto>>
{
    private readonly IUnitOfWorks _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly IAuthorizationService _authorizationService;

    private const string DefaultCurrency = "USD";

    public UpdateCampaignCommandHandler(
        IUnitOfWorks unitOfWork,
        TimeProvider timeProvider,
        IAuthorizationService authorizationService)
    {
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
        _authorizationService = authorizationService;
    }

    public async Task<Result<CampaignAdminDto>> Handle(
        UpdateCampaignCommand request,
        CancellationToken cancellationToken)
    {
        var repository = _unitOfWork.Repository<Campaign>();

        var campaign = await repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (campaign == null)
        {
            return Result<CampaignAdminDto>.Failure(
                ErrorCatalog.Campaign.NotFound);
        }

        var authorizationResult =
            await _authorizationService.AuthorizeAsync(
                request.User,
                campaign,
                "CampaignOwnership");

        if (!authorizationResult.Succeeded)
        {
            return Result<CampaignAdminDto>.Failure(
                ErrorCatalog.Campaign.NotFound);
        }

        var dto = request.Campaign;

        byte[] rowVersion;

        try
        {
            rowVersion = Convert.FromBase64String(dto.RowVersion);
        }
        catch (FormatException)
        {
            return Result<CampaignAdminDto>.Failure(
                ErrorCatalog.Validation.Failed);
        }

        repository.SetOriginalRowVersion(campaign, rowVersion);

        var category = await _unitOfWork.Repository<Category>()
            .GetByIdAsync(dto.CategoryId, cancellationToken);

        if (category == null)
        {
            return Result<CampaignAdminDto>.Failure(
                ErrorCatalog.Category.NotFound);
        }

        var updateResult = campaign.Update(
            dto.TitleAr,
            dto.TitleEn,
            dto.DescriptionAr,
            dto.DescriptionEn,
            Money.Create(dto.GoalAmount, DefaultCurrency),
            dto.EndDate,
            dto.CategoryId,
            _timeProvider.GetUtcNow().UtcDateTime);

        if (!updateResult.IsSuccess)
        {
            return Result<CampaignAdminDto>.Failure(
                updateResult.Error!);
        }

        await repository.UpdateAsync(campaign, cancellationToken);

        var saved = await _unitOfWork.TrySaveChangesAsync(
            cancellationToken);

        if (!saved)
        {
            return Result<CampaignAdminDto>.Failure(
                ErrorCatalog.Campaign.ConcurrencyConflict);
        }

        return Result<CampaignAdminDto>.Success(
            CampaignMapper.ToAdminDto(campaign));
    }
}