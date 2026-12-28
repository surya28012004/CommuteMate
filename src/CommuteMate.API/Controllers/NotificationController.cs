using CommuteMate.API.Extensions;
using CommuteMate.Core.DTOs;
using CommuteMate.Core.Entities;
using CommuteMate.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommuteMate.API.Controllers
{

    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResponse<NotificationResponse>>> GetMy(
            [FromQuery] PagedRequest request, CancellationToken ct)
            => Ok(await _notificationService.GetMyAsync(User.GetUserId(), request, ct));

        [HttpGet("unread-count")]
        public async Task<IActionResult> UnreadCount(CancellationToken ct)
            => Ok(new { unreadCount = await _notificationService.GetUnreadCountAsync(User.GetUserId(), ct) });

        [HttpPut("{id:int}/read")]
        public async Task<IActionResult> MarkAsRead(int id, CancellationToken ct)
        {
            await _notificationService.MarkAsReadAsync(id, User.GetUserId(), ct);
            return Ok(new { message = "Marked as read." });
        }

        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllAsRead(CancellationToken ct)
        {
            await _notificationService.MarkAllAsReadAsync(User.GetUserId(), ct);
            return Ok(new { message = "All notifications marked as read." });
        }
    }

}
