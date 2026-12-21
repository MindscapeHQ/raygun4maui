using Xunit;

namespace Raygun4Maui.Tests
{
    public class Raygun4MauiSettingsTests
    {
        [Fact]
        public void Defaults_RumDisabledWithDefaultEndpoints()
        {
            var settings = new Raygun4MauiSettings();

            Assert.False(settings.EnableRealUserMonitoring);
            Assert.False(settings.UseAppVersion);
            Assert.Equal("https://api.raygun.com/events", settings.RumApiEndpoint.AbsoluteUri);
            Assert.Equal(RumFeatures.None, settings.RumFeatureFlags);
            Assert.NotNull(settings.RaygunSettings);
            Assert.Equal("https://api.raygun.com/entries", settings.RaygunSettings.ApiEndpoint.AbsoluteUri);
            Assert.Null(settings.IgnoredViews);
            Assert.Null(settings.IgnoredUrls);
        }

        [Fact]
        public void RumFeatureFlags_CanBeCombined()
        {
            var settings = new Raygun4MauiSettings
            {
                RumFeatureFlags = RumFeatures.Network | RumFeatures.Page
            };

            Assert.True(settings.RumFeatureFlags.HasFlag(RumFeatures.Network));
            Assert.True(settings.RumFeatureFlags.HasFlag(RumFeatures.Page));
            Assert.False(settings.RumFeatureFlags.HasFlag(RumFeatures.AppleNativeTimings));
        }

        [Fact]
        public void IgnoredViewsAndUrls_CanBeConfigured()
        {
            var settings = new Raygun4MauiSettings
            {
                IgnoredViews = new List<string> { "SecretPage" },
                IgnoredUrls = new List<string> { "https://example.com/ignored" }
            };

            Assert.Contains("SecretPage", settings.IgnoredViews);
            Assert.Contains("https://example.com/ignored", settings.IgnoredUrls);
        }
    }
}
