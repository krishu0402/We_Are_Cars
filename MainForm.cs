using System;
using System.Drawing;
using System.Windows.Forms;
using WeAreCars.Models;

namespace WeAreCars
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(800, 600);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ShowWelcomeView();
        }

        private void btnNewBooking_Click(object sender, EventArgs e)
        {
            using (BookingForm bookingForm = new BookingForm())
            {
                if (bookingForm.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Booking created successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnConfirmedBookings_Click(object sender, EventArgs e)
        {
            ShowBookingsView();
        }

        private void btnHelpdesk_Click(object sender, EventArgs e)
        {
            MessageBox.Show("For assistance, please call our helpdesk at:\n1-800-WE-CARS (1-800-932-2777)\nOr email: support@wearecars.com",
                "Helpdesk",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void ShowWelcomeView()
        {
            ClearContentPanel();

            Label lblWelcome = new Label();
            lblWelcome.Text = "Welcome to WeAreCars Rental System";
            lblWelcome.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(250, 100);

            pnlContent.Controls.Add(lblWelcome);
        }

        private void ShowBookingsView()
        {
            ClearContentPanel();

            ListBox lstBookings = new ListBox();
            lstBookings.Font = new Font("Segoe UI", 10);
            lstBookings.Width = 700;
            lstBookings.Height = 350;
            lstBookings.Location = new Point(40, 20);

            var bookings = RentalSystem.Instance.GetAllBookings();
            foreach (var booking in bookings)
            {
                string item = $"{booking.BookingID} - {booking.Car} - Customer: {booking.Customer} - Days: {booking.Duration}";
                lstBookings.Items.Add(item);
            }

            Label lblCount = new Label();
            lblCount.Text = $"Total Bookings: {bookings.Count}";
            lblCount.Location = new Point(40, 380);
            lblCount.AutoSize = true;

            pnlContent.Controls.Add(lstBookings);
            pnlContent.Controls.Add(lblCount);
        }

        private void ClearContentPanel()
        {
            pnlContent.Controls.Clear();
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlNavigation = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnHelpdesk = new System.Windows.Forms.Button();
            this.btnConfirmedBookings = new System.Windows.Forms.Button();
            this.btnNewBooking = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlNavigation.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(800, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(172, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "WeAreCars";
            // 
            // pnlNavigation
            // 
            this.pnlNavigation.BackColor = System.Drawing.Color.LightSteelBlue;
            this.pnlNavigation.Controls.Add(this.btnLogout);
            this.pnlNavigation.Controls.Add(this.btnHelpdesk);
            this.pnlNavigation.Controls.Add(this.btnConfirmedBookings);
            this.pnlNavigation.Controls.Add(this.btnNewBooking);
            this.pnlNavigation.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlNavigation.Location = new System.Drawing.Point(0, 80);
            this.pnlNavigation.Name = "pnlNavigation";
            this.pnlNavigation.Size = new System.Drawing.Size(200, 520);
            this.pnlNavigation.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnLogout.Location = new System.Drawing.Point(20, 300);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(160, 50);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnHelpdesk
            // 
            this.btnHelpdesk.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnHelpdesk.Location = new System.Drawing.Point(20, 220);
            this.btnHelpdesk.Name = "btnHelpdesk";
            this.btnHelpdesk.Size = new System.Drawing.Size(160, 50);
            this.btnHelpdesk.TabIndex = 2;
            this.btnHelpdesk.Text = "Helpdesk";
            this.btnHelpdesk.UseVisualStyleBackColor = true;
            this.btnHelpdesk.Click += new System.EventHandler(this.btnHelpdesk_Click);
            // 
            // btnConfirmedBookings
            // 
            this.btnConfirmedBookings.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnConfirmedBookings.Location = new System.Drawing.Point(20, 140);
            this.btnConfirmedBookings.Name = "btnConfirmedBookings";
            this.btnConfirmedBookings.Size = new System.Drawing.Size(160, 50);
            this.btnConfirmedBookings.TabIndex = 1;
            this.btnConfirmedBookings.Text = "Confirmed Bookings";
            this.btnConfirmedBookings.UseVisualStyleBackColor = true;
            this.btnConfirmedBookings.Click += new System.EventHandler(this.btnConfirmedBookings_Click);
            // 
            // btnNewBooking
            // 
            this.btnNewBooking.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnNewBooking.Location = new System.Drawing.Point(20, 60);
            this.btnNewBooking.Name = "btnNewBooking";
            this.btnNewBooking.Size = new System.Drawing.Size(160, 50);
            this.btnNewBooking.TabIndex = 0;
            this.btnNewBooking.Text = "New Booking";
            this.btnNewBooking.UseVisualStyleBackColor = true;
            this.btnNewBooking.Click += new System.EventHandler(this.btnNewBooking_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(200, 80);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(600, 520);
            this.pnlContent.TabIndex = 2;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlNavigation);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WeAreCars - Rental System";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlNavigation.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlNavigation;
        private System.Windows.Forms.Button btnNewBooking;
        private System.Windows.Forms.Button btnConfirmedBookings;
        private System.Windows.Forms.Button btnHelpdesk;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlContent;
    }
}