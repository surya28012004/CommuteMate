using CommuteMate.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommuteMate.Core.Interfaces
{
    public interface IRealtimeNotifier
    {
        Task PushAsync(int userId, NotificationResponse notification, CancellationToken ct);
    }
}
