using CommuteMate.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommuteMate.Core.Interfaces
{
    public interface INotificationRepository
    {
        Task AddAsync(Notification notification, CancellationToken ct);

        Task<(List<Notification> Items, int TotalCount)> GetForUserAsync(
            int userId, int page, int pageSize, CancellationToken ct);

        Task<int> CountUnreadAsync(int userId, CancellationToken ct);

        // false = no such notification for this user
        Task<bool> MarkAsReadAsync(int notificationId, int userId, CancellationToken ct);

        Task MarkAllAsReadAsync(int userId, CancellationToken ct);
    }
}
