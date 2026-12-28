using CommuteMate.API.Hubs;
using CommuteMate.Core.DTOs;
using CommuteMate.Core.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace CommuteMate.API.NewFolder
{
    public class SignalRNotifier : IRealtimeNotifier
    {
        private readonly IHubContext<NotificationHub> _hub;
        private readonly ILogger<SignalRNotifier> _logger;

        public SignalRNotifier(IHubContext<NotificationHub> hub, ILogger<SignalRNotifier> logger)
        {
            _hub = hub;
            _logger = logger;
        }

        public async Task PushAsync(int userId, NotificationResponse notification, CancellationToken ct)
        {
            try
            {
                // User(...) matches the NameIdentifier claim, which is the user id in our JWT.
                await _hub.Clients.User(userId.ToString())
                    .SendAsync("notificationReceived", notification, ct);
            }
            catch (Exception ex)
            {
                // The push is best-effort. The DB row is saved, and the booking must not fail over it.
                _logger.LogWarning(ex, "Could not push notification to user {UserId}", userId);
            }
        }
    }
}
