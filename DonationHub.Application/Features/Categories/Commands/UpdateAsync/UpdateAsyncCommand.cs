using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Categories.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace DonationHub.Application.Features.Categories.Commands.UpdateAsync
{
    public class UpdateAsyncCommand : IRequest<Result<CategoryResponse>>
    {
        public Guid Id { get; set; }
        public UpdateCategoryRequest Request { get; set; } = null!;
    }
}
