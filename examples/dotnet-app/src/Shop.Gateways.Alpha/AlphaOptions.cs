using System.ComponentModel.DataAnnotations;

namespace Shop.Gateways.Alpha;

// Bound from configuration and validated at start: a missing address stops the host, not the first charge.
public sealed class AlphaOptions
{
    public const string SectionName = "Gateways:Alpha";

    [Required]
    public Uri? BaseAddress { get; set; }
}
