using Mindscape.Raygun4Net.Offline;
using Xunit;

namespace Raygun4Maui.Tests
{
    public class OfflineStoreTests
    {
        private sealed class NoOpSendStrategy : IBackgroundSendStrategy
        {
            public event Func<Task> OnSendAsync
            {
                add { }
                remove { }
            }

            public void Start()
            {
            }

            public void Stop()
            {
            }

            public void Dispose()
            {
            }
        }

        // In-memory OfflineStoreBase implementation. The shipping RaygunMauiOfflineStore
        // is file-system backed and its constructor touches FileSystem.AppDataDirectory
        // and Preferences, so it cannot be constructed on plain net10.0; this exercises
        // the same OfflineStoreBase queue/flush pipeline that store is built on.
        private sealed class InMemoryOfflineStore : OfflineStoreBase
        {
            private readonly List<CrashReportStoreEntry> _entries = new List<CrashReportStoreEntry>();

            public InMemoryOfflineStore()
                : base(new NoOpSendStrategy())
            {
            }

            public override Task<List<CrashReportStoreEntry>> GetAll(CancellationToken cancellationToken)
            {
                return Task.FromResult(new List<CrashReportStoreEntry>(_entries));
            }

            public override Task<bool> Save(string crashPayload, string apiKey, CancellationToken cancellationToken)
            {
                _entries.Add(new CrashReportStoreEntry
                {
                    Id = Guid.NewGuid(),
                    ApiKey = apiKey,
                    MessagePayload = crashPayload
                });
                return Task.FromResult(true);
            }

            public override Task<bool> Remove(Guid cacheEntryId, CancellationToken cancellationToken)
            {
                return Task.FromResult(_entries.RemoveAll(entry => entry.Id == cacheEntryId) > 0);
            }

            public Task FlushAsync()
            {
                return ProcessOfflineCrashReports();
            }
        }

        [Fact]
        public void UseOfflineStorage_RegistersStoreOnRaygunSettings()
        {
            var settings = new Raygun4MauiSettings();
            var store = new InMemoryOfflineStore();

            var result = settings.UseOfflineStorage(store);

            Assert.Same(settings, result);
            Assert.Same(store, settings.RaygunSettings.OfflineStore);
        }

        [Fact]
        public async Task OfflineStore_QueuesReportsAndFlushSendsAndClearsThem()
        {
            var store = new InMemoryOfflineStore();
            var sent = new List<string>();

            store.SetSendCallback((payload, apiKey, cancellationToken) =>
            {
                sent.Add(payload);
                return Task.CompletedTask;
            });

            Assert.True(await store.Save("payload-1", "api-key", CancellationToken.None));
            Assert.True(await store.Save("payload-2", "api-key", CancellationToken.None));

            var queued = await store.GetAll(CancellationToken.None);
            Assert.Equal(2, queued.Count);
            Assert.Contains(queued, entry => entry.MessagePayload == "payload-1");
            Assert.Contains(queued, entry => entry.MessagePayload == "payload-2");

            await store.FlushAsync();

            Assert.Equal(new[] { "payload-1", "payload-2" }, sent);
            Assert.Empty(await store.GetAll(CancellationToken.None));
        }
    }
}
