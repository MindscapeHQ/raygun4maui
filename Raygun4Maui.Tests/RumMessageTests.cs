using Mindscape.Raygun4Net;
using Raygun4Maui.MauiRUM;
using Xunit;

namespace Raygun4Maui.Tests
{
    public class RumMessageTests
    {
        private static RaygunRumMessage BuildMessage(RaygunRumEventInfo eventInfo)
        {
            return new RaygunRumMessage
            {
                EventData = new[] { eventInfo }
            };
        }

        [Fact]
        public void SessionStartEvent_SerializesWithTypeSessionAndUser()
        {
            var sessionId = Guid.NewGuid().ToString();
            var message = BuildMessage(new RaygunRumEventInfo
            {
                sessionId = sessionId,
                timestamp = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                type = "session_start",
                user = new RaygunIdentifierMessage("user@example.com"),
                version = "3.0.1",
                os = "Android",
                osVersion = "14",
                platform = "Pixel 8"
            });

            var json = SimpleJson.SerializeObject(message);

            Assert.Contains("\"type\":\"session_start\"", json);
            Assert.Contains(sessionId, json);
            Assert.Contains("user@example.com", json);
        }

        [Fact]
        public void TimingEvent_SerializesTimingDataPayload()
        {
            var timingData = new[]
            {
                new RaygunRumTimingData
                {
                    Name = "MainPage",
                    Timing = new RaygunRumTimingInfo
                    {
                        Type = "p",
                        Duration = 250
                    }
                }
            };

            var message = BuildMessage(new RaygunRumEventInfo
            {
                sessionId = Guid.NewGuid().ToString(),
                timestamp = DateTime.UtcNow,
                type = "mobile_event_timing",
                data = SimpleJson.SerializeObject(timingData)
            });

            var json = SimpleJson.SerializeObject(message);

            Assert.Contains("\"type\":\"mobile_event_timing\"", json);
            Assert.Contains("MainPage", json);
            Assert.Contains("250", json);
        }

        [Fact]
        public void Message_RoundTripsThroughSimpleJson()
        {
            var sessionId = Guid.NewGuid().ToString();
            var message = BuildMessage(new RaygunRumEventInfo
            {
                sessionId = sessionId,
                timestamp = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc),
                type = "session_end"
            });

            var json = SimpleJson.SerializeObject(message);
            var roundTripped = SimpleJson.DeserializeObject<RaygunRumMessage>(json);

            Assert.NotNull(roundTripped);
            Assert.Single(roundTripped.EventData);
            Assert.Equal(sessionId, roundTripped.EventData[0].sessionId);
            Assert.Equal("session_end", roundTripped.EventData[0].type);
        }
    }
}
