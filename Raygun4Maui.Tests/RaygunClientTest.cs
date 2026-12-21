using Mindscape.Raygun4Net;
using Xunit;

namespace Raygun4Maui.Tests
{
    public class RaygunClientTest
    {
        // RaygunMauiClient field-initialises RaygunMauiEnvironmentMessageBuilder, whose
        // initialisers read DeviceInfo.Current (e.g. NativeDeviceInfo.GetOsVersion).
        // On plain net10.0 without a MAUI host that throws
        // NotImplementedInReferenceAssemblyException, so the client cannot even be
        // constructed here. These tests are kept from the original smoke-test set and
        // are skipped until they can run on a MAUI device/emulator host.
        private const string RequiresMauiHost =
            "RaygunMauiClient cannot be constructed on plain net10.0: its environment message builder reads DeviceInfo.Current, which requires a MAUI host. See PR notes for issue #41.";

        private static RaygunMauiClient CreateClient(IRaygunMauiUserProvider userProvider = null)
        {
            var settings = new Raygun4MauiSettings();
            settings.RaygunSettings.ApiKey = "test-api-key";

            return new RaygunMauiClient(
                settings,
                userProvider ?? new RaygunMauiUserProvider(),
                Array.Empty<IMessageBuilder>());
        }

        private static async Task<RaygunMessage> CaptureSentMessageAsync(RaygunMauiClient client, Exception exception)
        {
            var completion = new TaskCompletionSource<RaygunMessage>();

            void Handler(object sender, RaygunSendingMessageEventArgs args)
            {
                completion.TrySetResult(args.Message);
            }

            client.SendingMessage += Handler;
            try
            {
                await client.SendInBackground(exception);
                return await completion.Task;
            }
            finally
            {
                client.SendingMessage -= Handler;
            }
        }

        [Fact(Skip = RequiresMauiHost)]
        public async Task Send_ProducesMessageWithNonNullDetails()
        {
            var client = CreateClient();

            var message = await CaptureSentMessageAsync(client, new Exception("Test exception"));

            Assert.NotNull(message);
            Assert.NotNull(message.Details);
        }

        [Fact(Skip = RequiresMauiHost)]
        public async Task Send_MessageDetailsEnvironmentIsPopulated()
        {
            var client = CreateClient();

            var message = await CaptureSentMessageAsync(client, new Exception("Test exception"));

            Assert.NotNull(message.Details.Environment);
        }

        [Fact(Skip = RequiresMauiHost)]
        public async Task Send_MessageDetailsClientIsPopulated()
        {
            var client = CreateClient();

            var message = await CaptureSentMessageAsync(client, new Exception("Test exception"));

            Assert.NotNull(message.Details.Client);
            Assert.Equal("Raygun4Maui", message.Details.Client.Name);
        }

        [Fact(Skip = RequiresMauiHost)]
        public async Task Send_MessageContainsUserIdentifier_WhenUserIsSet()
        {
            var userProvider = new RaygunMauiUserProvider();
            userProvider.SetUser(new RaygunIdentifierMessage("user@example.com"));
            var client = CreateClient(userProvider);

            var message = await CaptureSentMessageAsync(client, new Exception("Test exception"));

            Assert.NotNull(message.Details.User);
            Assert.Equal("user@example.com", message.Details.User.Identifier);
        }
    }
}
