using System;
using System.Drawing;
using System.Windows.Forms;

namespace CarService
{
    public class ReviewsForm : Form
    {
        private readonly Booking booking;
        private readonly ReviewManager reviews = new ReviewManager();

        private ComboBox cmbStars;
        private TextBox txtComment;
        private ListBox lstReviews;

        public ReviewsForm(Booking booking)
        {
            this.booking = booking;
            Text = "Reviews";
            Size = new Size(460, 480);
            StartPosition = FormStartPosition.CenterParent;

            var lblStars = new Label { Left = 20, Top = 20, Width = 60, Text = "Stars:" };
            cmbStars = new ComboBox { Left = 85, Top = 17, Width = 60, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStars.Items.AddRange(new object[] { 1, 2, 3, 4, 5 });
            cmbStars.SelectedIndex = 4;

            var lblComment = new Label { Left = 20, Top = 55, Width = 200, Text = "Comment (optional):" };
            txtComment = new TextBox { Left = 20, Top = 80, Width = 400, Height = 70, Multiline = true };
            var btnSubmit = new Button { Left = 20, Top = 160, Width = 400, Height = 34, Text = "Submit review" };
            lstReviews = new ListBox { Left = 20, Top = 210, Width = 400, Height = 220 };

            btnSubmit.Click += OnSubmit;
            Controls.AddRange(new Control[] { lblStars, cmbStars, lblComment, txtComment, btnSubmit, lstReviews });
            LoadList();
        }

        private void OnSubmit(object sender, EventArgs e)
        {
            string error;
            int stars = (int)cmbStars.SelectedItem;
            if (!reviews.AddReview(booking, stars, txtComment.Text, out error))
            {
                MessageBox.Show(error, "Review");
                return;
            }
            txtComment.Clear();
            LoadList();
            MessageBox.Show("Thanks for your review!", "Review");
        }

        private void LoadList()
        {
            lstReviews.Items.Clear();
            foreach (var r in reviews.GetAll())
                lstReviews.Items.Add("Booking #" + r.BookingId + "  |  " + new string('*', r.Stars) +
                                     (r.Comment.Length > 0 ? "  |  " + r.Comment : ""));
        }
    }
}
