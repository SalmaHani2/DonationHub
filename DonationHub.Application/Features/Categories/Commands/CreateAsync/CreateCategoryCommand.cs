using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Categories.DTOs;

namespace DonationHub.Application.Features.Categories.Commands.CreateAsync
{
    public class CreateCategoryCommand : IRequest<Result<CategoryResponse>>
    {
        public CreateCategoryRequest Request { get; set; } = null!;
    }
}