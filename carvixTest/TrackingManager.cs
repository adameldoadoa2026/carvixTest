namespace CarService
{
    public class TrackingManager
    {
        // Simulated progress: each step moves the SAME booking object forward.
        // (Member 4 owns the booking; ask him if he wants to change the status himself.)
        public void Advance(Booking b)
        {
            if (b == null || b.Status == BookingStatus.Cancelled || b.Status == BookingStatus.Completed) return;

            if (b.Status == BookingStatus.Waiting) b.Status = BookingStatus.InProgress;

            b.Progress += 25;
            if (b.Progress >= 100)
            {
                b.Progress = 100;
                b.Status = BookingStatus.Completed;
            }
        }

        public string StatusText(Booking b)
        {
            if (b == null) return "No booking selected";
            return "Booking #" + b.Id + " - " + b.Status + " (" + b.Progress + "%)" +
                   (b.IsPaid ? " - Paid" : "");
        }
    }
}
