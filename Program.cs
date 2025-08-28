using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace WeAreCars
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Show splash screen
            ShowSplashScreen();

            // Show login form
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // If login successful, show main form
                    Application.Run(new MainForm());
                }
            }
        }

        private static void ShowSplashScreen()
        {
            var splashForm = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.CenterScreen,
                Size = new Size(600, 400),
                BackColor = Color.White
            };

            var logo = new Label
            {
                Text = "🚗 WeAreCars",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.DodgerBlue,
                AutoSize = true,
                Location = new Point(
                    (splashForm.ClientSize.Width - 200) / 2,
                    splashForm.ClientSize.Height / 3)
            };

            var progressBar = new ProgressBar
            {
                Style = ProgressBarStyle.Marquee,
                Size = new Size(300, 20),
                Location = new Point(
                    (splashForm.ClientSize.Width - 300) / 2,
                    splashForm.ClientSize.Height / 2)
            };

            var versionLabel = new Label
            {
                Text = "Version 1.0",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(
                    splashForm.ClientSize.Width - 70,
                    splashForm.ClientSize.Height - 30)
            };

            splashForm.Controls.Add(logo);
            splashForm.Controls.Add(progressBar);
            splashForm.Controls.Add(versionLabel);
            splashForm.TopMost = true;
            splashForm.Show();

            // Simulate loading time
            Application.DoEvents();
            Thread.Sleep(2500); // 2.5 second splash screen

            splashForm.Close();
        }
    }
}