using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Admin.DTOs;
using MediatR;

namespace DonationHub.Application.Features.Admin.Commands;

public class CreateStaffAsyncCommand : IRequest<Result<CreateStaffResponse>>
{
   public CreateStaffRequest Request { get; set; }
    public CreateStaffAsyncCommand(CreateStaffRequest request)
    {
        Request = request;
    }
}