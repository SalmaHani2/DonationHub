using DonationHub.Application.Abstractions.Caching;
using DonationHub.Application.Common;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Categories.DTOs;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Query.GetAllAsync
{
    internal class GetAllAsyncHnadler : IRequestHandler<GetAllAsyncQuery, Result<List<CategoryResponse>>>
    {
        private readonly IUnitOfWorks _unitOfWork;
        private readonly ICacheService _cache;
        private readonly CacheOptions _cacheOptions;

        public GetAllAsyncHnadler(IUnitOfWorks unitOfWork, ICacheService cache,
         IOptions<CacheOptions> cacheOptions)
        {
            _unitOfWork = unitOfWork;
            _cache = cache;
            _cacheOptions = cacheOptions.Value;

        }

        public async Task<Result<List<CategoryResponse>>> Handle(
            GetAllAsyncQuery request,
            CancellationToken cancellationToken)
        {
            var response = await _cache.GetOrCreateAsync(
                "categories:all",
                async token =>
                {
                    var categories = await _unitOfWork
                        .Repository<Category>()
                        .GetAllAsync(token);

                    return categories.Select(category => new CategoryResponse
                    {
                        Id = category.Id,
                        NameAr = category.NameAr!,
                        NameEn = category.NameEn!,
                        DescriptionAr = category.DescriptionAr,
                        DescriptionEn = category.DescriptionEn
                    }).ToList();
                },
                TimeSpan.FromMinutes(_cacheOptions.CategoriesExpirationMinutes),
                cancellationToken: cancellationToken);

            return Result<List<CategoryResponse>>.Success(response!);
        }
    }
}
    
