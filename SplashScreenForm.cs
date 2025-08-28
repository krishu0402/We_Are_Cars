using System;
using System.Drawing;
using System.Windows.Forms;

namespace WeAreCars
{
    public class SplashScreenForm : Form
    {
        private readonly Timer _timer;
        private readonly Label _lblProgress;
        private int _progressValue;

        public SplashScreenForm()
        {
            // Basic form setup
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(0, 123, 255);
            this.ForeColor = Color.White;
            this.ClientSize = new Size(500, 300);
            this.DoubleBuffered = true;

            // Logo/Title
            var lblTitle = new Label
            {
                Text = "WeAreCars 🚗",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                AutoSize = true,
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            // Version info
            var lblVersion = new Label
            {
                Text = $"Version {Application.ProductVersion}",
                Font = new Font("Segoe UI", 9F),
                AutoSize = true,
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            // Progress label
            _lblProgress = new Label
            {
                Text = "Initializing...",
                Font = new Font("Segoe UI", 10F),
                AutoSize = true,
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };

            // Progress bar
            var progressBar = new ProgressBar
            {
                Style = ProgressBarStyle.Continuous,
                ForeColor = Color.FromArgb(0, 80, 200),
                BackColor = Color.White,
                Height = 10,
                Maximum = 100
            };

            // Layout container
            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 4,
                ColumnCount = 1,
                Padding = new Padding(20)
            };

            // Row setup
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20));

            // Add controls to layout
            mainPanel.Controls.Add(lblTitle, 0, 0);
            mainPanel.Controls.Add(lblVersion, 0, 1);
            mainPanel.Controls.Add(_lblProgress, 0, 2);
            mainPanel.Controls.Add(progressBar, 0, 3);

            // Center align
            lblTitle.Anchor = AnchorStyles.None;
            lblVersion.Anchor = AnchorStyles.None;
            _lblProgress.Anchor = AnchorStyles.None;
            progressBar.Dock = DockStyle.Bottom;

            this.Controls.Add(mainPanel);

            // Animation timer
            _timer = new Timer { Interval = 50 };
            _timer.Tick += Timer_Tick;
            _timer.Start();

            void Timer_Tick(object sender, EventArgs e)
            {
                if (_progressValue < 100)
                {
                    _progressValue += 2;
                    progressBar.Value = _progressValue;
                    _lblProgress.Text = GetLoadingMessage(_progressValue);
                }
                else
                {
                    _timer.Stop();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }

        private string GetLoadingMessage(int progress)
        {
            if (progress < 25)
                return "Loading core modules...";
            if (progress < 50)
                return "Initializing database...";
            if (progress < 75)
                return "Preparing UI...";
            return "Almost ready...";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var pen = new Pen(Color.FromArgb(100, 255, 255, 255), 2);
            try
            {
                e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
            }
            finally
            {
                pen.Dispose();
            }
        }
    }
}