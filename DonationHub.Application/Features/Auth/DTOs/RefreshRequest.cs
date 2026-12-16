using System.ComponentModel.DataAnnotations;

namespace DonationHub.Application.Features.Auth.DTOs;

public class RefreshRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}