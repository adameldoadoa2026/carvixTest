using System;
using System.Drawing;
using System.Windows.Forms;

namespace CarService
{
    public class TrackingForm : Form
    {
        private readonly Booking booking;
        private readonly TrackingManager tracking = new TrackingManager();
        private readonly PaymentManager payment = new PaymentManager();
        private readonly RewardManager rewards = new RewardManager();

        private Label lblStatus;
        private ProgressBar bar;
        private Button btnAdvance, btnPay;
        private TextBox txtReceipt;

        public TrackingForm(Booking booking)
        {
            this.booking = booking;
            Text = "Tracking";
            Size = new Size(460, 420);
            StartPosition = FormStartPosition.CenterParent;

            lblStatus = new Label { Left = 20, Top = 20, Width = 400, Height = 24, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            bar = new ProgressBar { Left = 20, Top = 55, Width = 400, Height = 24, Minimum = 0, Maximum = 100 };
            btnAdvance = new Button { Left = 20, Top = 95, Width = 190, Height = 34, Text = "Advance progress" };
            btnPay = new Button { Left = 230, Top = 95, Width = 190, Height = 34, Text = "Pay (demo)" };
            txtReceipt = new TextBox { Left = 20, Top = 150, Width = 400, Height = 200, Multiline = true, ReadOnly = true };

            btnAdvance.Click += delegate { tracking.Advance(this.booking); Refresh2(); };
            btnPay.Click += OnPay;

            Controls.AddRange(new Control[] { lblStatus, bar, btnAdvance, btnPay, txtReceipt });
            Refresh2();
        }

        private void OnPay(object sender, EventArgs e)
        {
            string error;
            Receipt r = payment.Pay(booking, out error);
            if (r == null) { MessageBox.Show(error, "Payment"); return; }

            txtReceipt.Text = r.ToText();
            int pts = rewards.AwardPoints(booking);
            if (pts > 0) txtReceipt.Text += "\r\n\r\nYou earned " + pts + " reward points!";
            Refresh2();
        }

        private void Refresh2()
        {
            lblStatus.Text = tracking.StatusText(booking);
            bar.Value = Math.Min(100, Math.Max(0, booking.Progress));
            btnAdvance.Enabled = booking.Status != BookingStatus.Completed && booking.Status != BookingStatus.Cancelled;
            string reason;
            btnPay.Enabled = payment.CanPay(booking, out reason);
        }
    }
}
