using FitPlatform.Application.Providers;
using Xunit;

namespace Showcase.Tests;

public sealed class WorkLocationLinkTests
{
    [Theory]
    [InlineData("https://maps.google.com/")]
    [InlineData("https://maps.google.com.lb/maps/place/Example")]
    [InlineData("https://www.google.com/maps/place/Example")]
    [InlineData("https://goo.gl/maps/example")]
    [InlineData("https://maps.app.goo.gl/example")]
    public async Task WorkLocationCreate_AcceptsTrustedGoogleMapsUrls(string url)
    {
        var result = await new WorkLocationLinkValidator()
            .ValidateAsync(new WorkLocationLink(url));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("https://maps.google.com.evil.example/maps/place/Example")]
    [InlineData("https://google.com.evil.example/maps/place/Example")]
    [InlineData("http://maps.google.com/maps/place/Example")]
    [InlineData("https://example.com/maps/place/Example")]
    public async Task WorkLocationCreate_RejectsUntrustedGoogleMapsUrls(string url)
    {
        var result = await new WorkLocationLinkValidator()
            .ValidateAsync(new WorkLocationLink(url));

        Assert.Contains(result.Errors, error =>
            error.ErrorMessage.Contains("trusted Google Maps", StringComparison.OrdinalIgnoreCase));
    }

}
