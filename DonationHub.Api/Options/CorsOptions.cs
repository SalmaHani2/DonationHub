
using System.ComponentModel.DataAnnotations;

namespace DonationHub.Api.Options;

public class CorsOptions
{
    public const string SectionName = "Cors";

    [Required]
    [MinLength(1)]
    public string[] AllowedOrigins { get; set; } = [];

    [Required]
    [MinLength(1)]
    public string[] AllowedMethods { get; set; } = [];

    [Required]
    [MinLength(1)]
    public string[] AllowedHeaders { get; set; } = [];
}
