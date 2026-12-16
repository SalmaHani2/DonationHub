using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Auth.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Auth.Commands.RefreshAsync;

public class RefreshAsyncCommand : IRequest<Result<LoginResponse>>
{
    public RefreshRequest Request { get; set; }
    public RefreshAsyncCommand(RefreshRequest request)
    {
        Request = request;
    }
}