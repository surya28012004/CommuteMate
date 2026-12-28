using CommuteMate.Core.DTOs;
using CommuteMate.Core.Entities;
using CommuteMate.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommuteMate.Services.Notifications
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public NotificationService(
            INotificationRepository notificationRepository,
            IRealtimeNotifier realtimeNotifier)
        {
            _notificationRepository = notificationRepository;
            _realtimeNotifier = realtimeNotifier;
        }

        public async Task NotifyAsync(int userId, string title, string message, CancellationToken ct)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                IsRead = false,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _notificationRepository.AddAsync(notification, ct);     // permanent record first
            await _realtimeNotifier.PushAsync(userId, MapToResponse(notification), ct);  // then the bonus push
        }

        public async Task<PagedResponse<NotificationResponse>> GetMyAsync(
            int userId, PagedRequest request, CancellationToken ct)
        {
            var (items, total) = await _notificationRepository
                .GetForUserAsync(userId, request.Page, request.PageSize, ct);

            return new PagedResponse<NotificationResponse>
            {
                Data = items.Select(MapToResponse).ToList(),
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = total
            };
        }

        public Task<int> GetUnreadCountAsync(int userId, CancellationToken ct)
            => _notificationRepository.CountUnreadAsync(userId, ct);

        public async Task MarkAsReadAsync(int notificationId, int userId, CancellationToken ct)
        {
            var found = await _notificationRepository.MarkAsReadAsync(notificationId, userId, ct);

            if (!found)
            {
                throw new DllNotFoundException("Notification not found.");   // 404, never 403
            }
        }

        public Task MarkAllAsReadAsync(int userId, CancellationToken ct)
            => _notificationRepository.MarkAllAsReadAsync(userId, ct);

        private static NotificationResponse MapToResponse(Notification n) => new()
        {
            Id = n.Id,
            Title = n.Title,
            Message = n.Message,
            IsRead = n.IsRead,
            CreatedAtUtc = n.CreatedAtUtc
        };
    }

}
