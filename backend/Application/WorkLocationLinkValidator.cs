using FluentValidation;

namespace FitPlatform.Application.Providers;

public sealed record WorkLocationLink(string? GoogleMapsUrl);

public sealed class WorkLocationLinkValidator : AbstractValidator<WorkLocationLink>
{
    public WorkLocationLinkValidator()
    {
        RuleFor(request => request.GoogleMapsUrl)
            .MaximumLength(2048)
            .Must(BeOptionalTrustedGoogleMapsUrl)
            .WithMessage("GoogleMapsUrl must be an HTTPS URL on a trusted Google Maps host.");
    }

    private static bool BeOptionalTrustedGoogleMapsUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return true;
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps ||
            !string.IsNullOrEmpty(uri.UserInfo) ||
            !(uri.IsDefaultPort || uri.Port == 443))
        {
            return false;
        }

        var host = uri.IdnHost.ToLowerInvariant();
        var path = uri.AbsolutePath;
        if ((host is "google.com" or "www.google.com") &&
            (path.Equals("/maps", StringComparison.OrdinalIgnoreCase) ||
             path.StartsWith("/maps/", StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        if (host == "goo.gl" &&
            (path.Equals("/maps", StringComparison.OrdinalIgnoreCase) ||
             path.StartsWith("/maps/", StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        if (host == "maps.app.goo.gl") return path.Length > 1;
        if (!host.StartsWith("maps.google.", StringComparison.Ordinal)) return false;

        var suffixParts = host["maps.google.".Length..].Split('.');
        return suffixParts switch
        {
            [var topLevel] => IsAsciiLetters(topLevel, 2, 3),
            ["com" or "co", var country] => IsAsciiLetters(country, 2, 2),
            _ => false
        };
    }

    private static bool IsAsciiLetters(string value, int minimumLength, int maximumLength) =>
        value.Length >= minimumLength &&
        value.Length <= maximumLength &&
        value.All(character => character is >= 'a' and <= 'z');
}
