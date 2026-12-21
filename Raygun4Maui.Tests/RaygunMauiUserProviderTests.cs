using Mindscape.Raygun4Net;
using Raygun4Maui.AppEvents;
using Xunit;

namespace Raygun4Maui.Tests
{
    public class RaygunMauiUserProviderTests
    {
        [Fact]
        public void GetUser_BeforeSetUser_ReturnsNull()
        {
            var provider = new RaygunMauiUserProvider();

            Assert.Null(provider.GetUser());
        }

        [Fact]
        public void SetUser_ThenGetUser_ReturnsThatUser()
        {
            var provider = new RaygunMauiUserProvider();
            var user = new RaygunIdentifierMessage("user@example.com")
            {
                Email = "user@example.com",
                FullName = "Test User",
                IsAnonymous = false
            };

            provider.SetUser(user);

            var current = provider.GetUser();
            Assert.Same(user, current);
            Assert.Equal("user@example.com", current.Identifier);
        }

        [Fact]
        public void SetUser_PublishesRaygunUserChangedEvent()
        {
            var provider = new RaygunMauiUserProvider();
            var user = new RaygunIdentifierMessage("user@example.com");
            RaygunUserChanged published = null;

            void Handler(RaygunUserChanged args)
            {
                published = args;
            }

            RaygunAppEventPublisher.RaygunUserChanged += Handler;
            try
            {
                provider.SetUser(user);
            }
            finally
            {
                RaygunAppEventPublisher.RaygunUserChanged -= Handler;
            }

            Assert.NotNull(published);
            Assert.Same(user, published.User);
        }
    }
}
