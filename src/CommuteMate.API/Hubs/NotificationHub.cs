using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CommuteMate.API.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
    }
}
