using System;
using System.Drawing;
using System.Windows.Forms;

namespace CarService
{
    public class RewardsForm : Form
    {
        private readonly RewardManager rewards = new RewardManager();
        private Label lblPoints;
        private ListBox lstActivity;

        public RewardsForm()
        {
            Text = "Rewards";
            Size = new Size(460, 420);
            StartPosition = FormStartPosition.CenterParent;

            lblPoints = new Label { Left = 20, Top = 20, Width = 400, Height = 30, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            var lblRecent = new Label { Left = 20, Top = 60, Width = 300, Text = "Recent activity (newest first):" };
            lstActivity = new ListBox { Left = 20, Top = 85, Width = 400, Height = 270 };

            Controls.AddRange(new Control[] { lblPoints, lblRecent, lstActivity });
            Shown += delegate { Reload(); };
            Reload();
        }

        private void Reload()
        {
            lblPoints.Text = "Total points: " + rewards.TotalPoints();
            lstActivity.Items.Clear();
            foreach (var a in rewards.RecentActivities())
                lstActivity.Items.Add(a.Date.ToString("yyyy-MM-dd HH:mm") + "  -  " + a.Description);
        }
    }
}
