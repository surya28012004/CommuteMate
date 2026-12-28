using CommuteMate.Core.Entities;
using CommuteMate.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommuteMate.Data.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly AppDbContext _context;

        public NotificationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Notification notification, CancellationToken ct)
        {
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<(List<Notification> Items, int TotalCount)> GetForUserAsync(
            int userId, int page, int pageSize, CancellationToken ct)
        {
            var query = _context.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId);

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(n => n.CreatedAtUtc)
                .ThenByDescending(n => n.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, total);
        }

        public Task<int> CountUnreadAsync(int userId, CancellationToken ct)
        {
            return _context.Notifications
                .AsNoTracking()
                .CountAsync(n => n.UserId == userId && !n.IsRead, ct);
        }

        public async Task<bool> MarkAsReadAsync(int notificationId, int userId, CancellationToken ct)
        {
            // Ownership is in the WHERE clause: someone else's id affects 0 rows.
            var rows = await _context.Notifications
                .Where(n => n.Id == notificationId && n.UserId == userId)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true), ct);

            return rows > 0;
        }

        public Task MarkAllAsReadAsync(int userId, CancellationToken ct)
        {
            return _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true), ct);
        }
    }

}
