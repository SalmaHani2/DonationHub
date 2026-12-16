using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Auth.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Auth.Query.GetCurrentUserAsync;

public class GetCurrentUserQuery : IRequest<Result<UserProfileResponse>>
{
    public Guid UserId { get; set; }
}