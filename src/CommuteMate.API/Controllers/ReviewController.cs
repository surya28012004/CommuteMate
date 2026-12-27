using CommuteMate.API.Extensions;
using CommuteMate.Core.DTOs;
using CommuteMate.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommuteMate.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }
        [HttpPost]
        public async Task<ActionResult<ReviewResponse>> Create(
            [FromBody] CreateReviewRequest request,
            CancellationToken ct)
        {
            var result = await _reviewService.CreateAsync(request, User.GetUserId(), ct);
            return Ok(result);
        }
        [HttpGet("user/{userId:int}")]
        public async Task<ActionResult<UserReviewsResponse>> GetForUser(int userId,[FromQuery] GetUserReviewsRequest request,CancellationToken ct)
        {
            var result = await _reviewService.GetForUserAsync(
                userId,
                request.Page,
                request.PageSize,
                ct);

            return Ok(result);
        }

    }
}
