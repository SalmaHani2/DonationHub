using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Auth.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Auth.Commands.RegisterAsync;

public class RegisterAsyncCommand : IRequest<Result<RegisterResponse>>
{
    public RegisterRequest Request { get; set; }
}