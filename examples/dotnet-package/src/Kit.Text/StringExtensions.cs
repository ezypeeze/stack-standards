using System.Text.RegularExpressions;

namespace Kit.Text;

/// <summary>
/// Extension methods for strings.
/// </summary>
public static partial class StringExtensions
{
    /// <summary>
    /// Turns the text into a lowercase slug of letters, digits and single hyphens.
    /// </summary>
    public static string ToSlug(this string source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return NonSlugCharacters().Replace(source.ToLowerInvariant(), "-").Trim('-');
    }

    // partial only for a source generator.

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonSlugCharacters();
}
