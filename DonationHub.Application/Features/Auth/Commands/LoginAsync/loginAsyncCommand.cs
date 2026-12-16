using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Auth.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Auth.Commands.LoginAsync;

public class LoginAsyncCommand : IRequest<Result<LoginResponse>>
{
   public LoginRequest Request { get; set; }
    public LoginAsyncCommand(LoginRequest request)
    {
        Request = request;
    }
}