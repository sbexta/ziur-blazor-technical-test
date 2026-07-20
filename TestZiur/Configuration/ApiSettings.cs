using System.ComponentModel.DataAnnotations;

namespace TestZiur.Configuration;

public class ApiSettings
{
    public const string SectionName = "ApiSettings";

    [Required]
    public string BaseUrl { get; set; } = string.Empty;

    [Required]
    public string DocumentosEndpoint { get; set; } = string.Empty;

    [Required]
    public string Token { get; set; } = string.Empty;
}
