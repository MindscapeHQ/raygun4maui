using Mindscape.Raygun4Net;
using Xunit;

namespace Raygun4Maui.Tests
{
    public class AppVersionMessageBuilderTests
    {
        [Fact]
        public void Constructor_NullSettings_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new AppVersionMessageBuilder(null));
        }

        [Fact]
        public async Task Apply_WhenUseAppVersionDisabled_LeavesVersionUnchanged()
        {
            var settings = new Raygun4MauiSettings { UseAppVersion = false };
            var builder = new AppVersionMessageBuilder(settings);
            var message = new RaygunMessage();
            message.Details.Version = "1.2.3";

            var result = await builder.Apply(message, new Exception("Test exception"));

            Assert.Same(message, result);
            Assert.Equal("1.2.3", result.Details.Version);
        }
    }
}
