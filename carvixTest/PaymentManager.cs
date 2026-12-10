using System;

namespace CarService
{
    public class Receipt
    {
        public int BookingId;
        public double Amount;
        public DateTime PaidAt;

        public string ToText()
        {
            return "----- DEMO RECEIPT -----\r\n" +
                   "Booking #" + BookingId + "\r\n" +
                   "Amount: " + Amount.ToString("0.00") + "\r\n" +
                   "Paid at: " + PaidAt.ToString("yyyy-MM-dd HH:mm") + "\r\n" +
                   "Thank you!";
        }
    }

    public class PaymentManager
    {
        // Payment is allowed only for a Completed and unpaid booking
        public bool CanPay(Booking b, out string reason)
        {
            reason = "";
            if (b == null) { reason = "No booking selected."; return false; }
            if (b.Status != BookingStatus.Completed) { reason = "Booking is not completed yet."; return false; }
            if (b.IsPaid) { reason = "Booking is already paid."; return false; }
            return true;
        }

        public Receipt Pay(Booking b, out string error)
        {
            if (!CanPay(b, out error)) return null;
            b.IsPaid = true;
            return new Receipt { BookingId = b.Id, Amount = b.TotalPrice, PaidAt = DateTime.Now };
        }
    }
}
