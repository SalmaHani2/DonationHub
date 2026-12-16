using DonationHub.Application;
using DonationHub.Application.Common;
using DonationHub.Application.Common.Errors;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Application.Localization;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Campaigns.Command.CreateCampaign;

public class CreateCampaignCommandHandler
    : IRequestHandler<CreateCampaignCommand, Result<CampaignAdminDto>>
{
    private readonly IUnitOfWorks _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly IStringLocalizer<SharedResource> _localizer;

    private const string DefaultCurrency = "USD";

    public CreateCampaignCommandHandler(
        IUnitOfWorks unitOfWork,
        TimeProvider timeProvider,
        IStringLocalizer<SharedResource> localizer)
    {
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
        _localizer = localizer;

    }

    public async Task<Result<CampaignAdminDto>> Handle(
        CreateCampaignCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Campaign;

        var category = await _unitOfWork.Repository<Category>()
            .GetByIdAsync(dto.CategoryId, cancellationToken);

        if (category == null)
        {
            return Result<CampaignAdminDto>.Failure(
                new Error(
                    ErrorCatalog.Category.NotFound.Code,
                    _localizer["Error.CategoryNotFound"].Value,
                    ErrorType.NotFound));
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;

        var campaignResult = Campaign.Create(
            Money.Create(dto.GoalAmount, DefaultCurrency),
            dto.EndDate,
            now,
            request.CreatedByUserId);

        if (!campaignResult.IsSuccess)
        {
            return Result<CampaignAdminDto>.Failure(
                campaignResult.Error!);
        }

        var campaign = campaignResult.Value!;

        await _unitOfWork.Repository<Campaign>()
            .AddAsync(campaign, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CampaignAdminDto>.Success(
            CampaignMapper.ToAdminDto(campaign));
    }
}