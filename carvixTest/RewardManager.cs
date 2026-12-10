using System.Collections.Generic;

namespace CarService
{
    public class RewardManager
    {
        // Award points ONCE per booking, only if Completed and Paid.
        // Returns points awarded (0 if not eligible or already awarded).
        public int AwardPoints(Booking b)
        {
            if (b == null || b.Status != BookingStatus.Completed || !b.IsPaid || b.PointsAwarded)
                return 0;

            int points = (int)(b.TotalPrice / 10);   // 1 point per 10 currency units
            if (points < 1) points = 1;

            b.PointsAwarded = true;
            AppState.Points += points;
            AppState.Activities.AddFirst(new Activity
            {
                Description = "Earned " + points + " points for booking #" + b.Id
            });
            return points;
        }

        public int TotalPoints() { return AppState.Points; }

        // Newest first (AddFirst puts the newest at the head of the list)
        public List<Activity> RecentActivities()
        {
            var list = new List<Activity>();
            foreach (var a in AppState.Activities) list.Add(a);
            return list;
        }
    }
}
