using CommuteMate.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommuteMate.Core.Interfaces
{
    public interface INotificationService
    {
        // Called by other services (booking, cancel, ...)
        Task NotifyAsync(int userId, string title, string message, CancellationToken ct);

        Task<PagedResponse<NotificationResponse>> GetMyAsync(int userId, PagedRequest request, CancellationToken ct);
        Task<int> GetUnreadCountAsync(int userId, CancellationToken ct);
        Task MarkAsReadAsync(int notificationId, int userId, CancellationToken ct);
        Task MarkAllAsReadAsync(int userId, CancellationToken ct);
    }
}
