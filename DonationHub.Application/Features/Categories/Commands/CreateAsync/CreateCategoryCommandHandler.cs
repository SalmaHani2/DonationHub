using DonationHub.Application.Common;
using DonationHub.Application.Common.Errors;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Categories.DTOs;
using DonationHub.Application.Localization;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Localization;

namespace DonationHub.Application.Features.Categories.Commands.CreateAsync;

public class CreateCategoryCommandHandler
    : IRequestHandler<CreateCategoryCommand, Result<CategoryResponse>>
{
    private readonly IUnitOfWorks _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public CreateCategoryCommandHandler(
        IUnitOfWorks unitOfWork,
        TimeProvider timeProvider,
        IStringLocalizer<SharedResource> localizer)
    {
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
        _localizer = localizer;
    }

    public async Task<Result<CategoryResponse>> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var currentTime = _timeProvider.GetUtcNow().UtcDateTime;

        var nameAr = request.Request.NameAr.Trim();
        var nameEn = request.Request.NameEn.Trim();

        var existingCategory = await _unitOfWork.Repository<Category>()
            .FirstOrDefaultAsync(
                c => c.NameAr == nameAr || c.NameEn == nameEn,
                cancellationToken);

        if (existingCategory is not null)
        {
            return Result<CategoryResponse>.Failure(
                new Error(
                    "Category.NameAlreadyExists",
                    _localizer["Error.DuplicateCategory"].Value,
                    ErrorType.Conflict));
        }

        var category = Category.Create(
            request.Request.NameAr,
            request.Request.NameEn,
            request.Request.DescriptionAr,
            request.Request.DescriptionEn,
            currentTime);

        await _unitOfWork.Repository<Category>()
            .AddAsync(category, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new CategoryResponse
        {
            Id = category.Id,
            NameAr = category.NameAr,
            NameEn = category.NameEn,
            DescriptionAr = category.DescriptionAr,
            DescriptionEn = category.DescriptionEn
        };

        return Result<CategoryResponse>.Success(response);
    }
}