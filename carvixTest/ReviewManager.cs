using System.Collections.Generic;

namespace CarService
{
    public class ReviewManager
    {
        public bool HasReview(int bookingId)
        {
            foreach (var r in AppState.Reviews)
                if (r.BookingId == bookingId) return true;
            return false;
        }

        public bool AddReview(Booking b, int stars, string comment, out string error)
        {
            error = "";
            if (b == null) { error = "No booking selected."; return false; }
            if (b.Status != BookingStatus.Completed) { error = "You can review only a completed booking."; return false; }
            if (stars < 1 || stars > 5) { error = "Stars must be from 1 to 5."; return false; }
            if (HasReview(b.Id)) { error = "This booking already has a review."; return false; }

            AppState.Reviews.Add(new Review
            {
                BookingId = b.Id,
                Stars = stars,
                Comment = (comment ?? "").Trim()   // comment is optional
            });
            return true;
        }

        public List<Review> GetAll() { return AppState.Reviews; }
    }
}
