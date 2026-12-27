using CommuteMate.Core.DTOs;
using CommuteMate.Core.Entities;
using CommuteMate.Core.Exceptions;
using CommuteMate.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommuteMate.Services.Reviews
{
    public class ReviewService:IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IUserRepository _userRepository;
        public ReviewService(IReviewRepository reviewRepository,IUserRepository userRepository)
        {
            _reviewRepository = reviewRepository;
            _userRepository = userRepository;
        }
        public async Task<ReviewResponse> CreateAsync(CreateReviewRequest request, int giverID, CancellationToken ct)
        {
            var Booking = await _reviewRepository.GetCompletedBookingAsync(request.bookingId, ct);
            if (Booking == null)
            {
                throw new InvalidOperationException("Booking not found or not completed.");
            }
            int receiverId;
            if (Booking.PassengerId == giverID)
            {
                receiverId = Booking.Ride.PublisherId;
            }
            else if (Booking.Ride.PublisherId == giverID)
            {
                receiverId = Booking.PassengerId;
            }
            else
            {
                throw new InvalidOperationException("Giver is not part of the booking.");
            }
            var review = new Review
            {
                BookingId = Booking.Id,
                GiverId = giverID,
                ReceiverId = receiverId,
                Rating = request.Rating,
                Comment = request.Comment,
                CreatedAtUtc = DateTime.UtcNow
            };
            var result = await _reviewRepository.AddReviewAndUpdateAverageAsync(review, ct);
            if (!result)
            {
                throw new InvalidOperationException("Failed to add review or update average rating.");
            }
            return new ReviewResponse
            {
                Id = review.Id,
                BookingId = review.BookingId,
                GiverId = review.GiverId,
                ReceiverId = review.ReceiverId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAtUtc = review.CreatedAtUtc
            };
        }
        public async Task<UserReviewsResponse> GetForUserAsync(
    int userId,
    int page,
    int pageSize,
    CancellationToken ct)
        {
            var user = await _userRepository.GetByIdAsync(userId, ct);

            if (user is null)
            {
                throw new ResourceNotFoundException("User not found.");
            }

            var reviews = await _reviewRepository.GetForReceiverAsync(
                userId,
                page,
                pageSize,
                ct);

            var totalReviews = await _reviewRepository.CountForReceiverAsync(
                userId,
                ct);

            return new UserReviewsResponse
            {
                Data = reviews.Select(review => new ReviewResponse
                {
                    Id = review.Id,
                    BookingId = review.BookingId,
                    GiverId = review.GiverId,
                    ReceiverId = review.ReceiverId,
                    Rating = review.Rating,
                    Comment = review.Comment,
                    CreatedAtUtc = review.CreatedAtUtc
                }).ToList(),
                AverageRating = user.AverageRating,
                TotalReviews = totalReviews
            };
        }

    }
}
