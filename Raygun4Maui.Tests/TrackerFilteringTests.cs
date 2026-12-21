using Raygun4Maui.MauiRUM.EventTrackers;
using Xunit;

namespace Raygun4Maui.Tests
{
    public class TrackerFilteringTests
    {
        [Fact]
        public void ViewTracker_ShouldIgnore_UsesIgnoredViewsFromSettings()
        {
            var settings = new Raygun4MauiSettings
            {
                IgnoredViews = new List<string> { "SecretPage", "AdminPage" }
            };
            RaygunViewTracker.Init(settings);

            Assert.True(RaygunViewTracker.ShouldIgnore("SecretPage"));
            Assert.True(RaygunViewTracker.ShouldIgnore("AdminPage"));
            Assert.False(RaygunViewTracker.ShouldIgnore("MainPage"));
        }

        [Fact]
        public void NetworkTracker_ShouldIgnore_UsesIgnoredUrlsAndDefaultEndpoints()
        {
            var settings = new Raygun4MauiSettings
            {
                IgnoredUrls = new List<string> { "https://example.com/ignored" }
            };
            RaygunNetworkTracker.Init(settings);

            Assert.True(RaygunNetworkTracker.ShouldIgnore("https://example.com/ignored"));

            // Raygun's own endpoints are always ignored so it does not track its own traffic
            Assert.True(RaygunNetworkTracker.ShouldIgnore(settings.RumApiEndpoint.AbsoluteUri));
            Assert.True(RaygunNetworkTracker.ShouldIgnore(settings.RaygunSettings.ApiEndpoint.AbsoluteUri));

            Assert.False(RaygunNetworkTracker.ShouldIgnore("https://example.com/api/data"));
            Assert.True(RaygunNetworkTracker.ShouldIgnore(null));
            Assert.True(RaygunNetworkTracker.ShouldIgnore(string.Empty));
        }
    }
}
