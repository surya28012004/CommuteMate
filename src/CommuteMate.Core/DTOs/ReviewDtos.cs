using CommuteMate.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CommuteMate.Core.DTOs
{
    public class GetUserReviewsRequest
    {
        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        [Range(1, 50)]
        public int PageSize { get; set; } = 10;
    }

    public class UserReviewsResponse
    {
        public List<ReviewResponse> Data { get; set; } = new();
        public decimal AverageRating { get; set; }
        public int TotalReviews { get; set; }
    }

    public class CreateReviewRequest
    {
        [Range(1,5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }
        [StringLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
        public string Comment { get; set; } = string.Empty;
        public int bookingId { get; set; }

    }
    public class ReviewResponse 
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int GiverId { get; set; }
        public int ReceiverId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; }

    }

}
