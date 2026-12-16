using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Categories.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Categories.Query.GetByIdAsync
{
    public class GetByIdAsyncQuery : IRequest<Result<CategoryResponse>>
    {
        public Guid Id { get; set; }
    }
}
