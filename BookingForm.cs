using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

namespace WeAreCars
{
    public class BookingForm : Form
    {
        // Public properties to access booking data
        public string CustomerName { get; private set; }
        public string CustomerAddress { get; private set; }
        public int CustomerAge { get; private set; }
        public bool HasDrivingLicense { get; private set; }
        public int Duration { get; private set; }
        public string CarType { get; private set; }
        public string FuelType { get; private set; }
        public bool UnlimitedMileage { get; private set; }
        public bool BreakdownCover { get; private set; }
        public string PaymentMethod { get; private set; }
        public string CardNumber { get; private set; }
        public string ExpiryDate { get; private set; }
        public string CVV { get; private set; }
        public decimal TotalPrice { get; private set; }
        public DateTime BookingDate { get; private set; }

        // List to store confirmed bookings
        private static List<BookingForm> confirmedBookings = new List<BookingForm>();

        // UI Controls
        private TabControl tabControl;
        private TextBox txtFirstName, txtSurname, txtAddress;
        private NumericUpDown nudAge, nudDays;
        private CheckBox chkDrivingLicense;
        private ComboBox cboCarType, cboFuelType, cboPaymentMethod;
        private CheckBox chkUnlimitedMileage, chkBreakdownCover;
        private RichTextBox rtbSummary;
        private Button btnConfirm, btnCancel, btnPrint, btnNext, btnPrevious, btnViewBookings;
        private TextBox txtCardNumber, txtExpiryDate, txtCVV;

        // Color scheme
        private readonly Color PrimaryColor = Color.FromArgb(0, 122, 204);
        private readonly Color SecondaryColor = Color.FromArgb(240, 240, 240);
        private readonly Color AccentColor = Color.FromArgb(76, 175, 80);
        private readonly Color WarningColor = Color.FromArgb(255, 87, 87);
        private readonly Color HighlightColor = Color.FromArgb(255, 193, 7);
        private readonly Color DarkTextColor = Color.FromArgb(52, 73, 94);
        private readonly Color PurpleAccent = Color.FromArgb(147, 112, 219);

        // Emoji support
        private const string CheckEmoji = "✓";
        private const string CrossEmoji = "✗";
        private const string CarEmoji = "🚗";
        private const string FuelEmoji = "⛽";
        private const string CalendarEmoji = "📅";
        private const string MoneyEmoji = "💰";
        private const string LicenseEmoji = "📝";
        private const string CustomerEmoji = "👤";
        private const string AddressEmoji = "🏠";
        private const string AgeEmoji = "🎂";
        private const string PaymentEmoji = "💳";
        private const string SecurityEmoji = "🔒";
        private const string BookingsEmoji = "📋";

        public BookingForm()
        {
            InitializeForm();
            InitializeTabs();
            InitializeNavigation();
            this.DoubleBuffered = true;
        }

        private void InitializeForm()
        {
            this.Text = "Premium Car Rental - Booking System 🚘💨";
            this.ClientSize = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = SecondaryColor;
            this.Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Regular);
            this.Padding = new Padding(10);
        }

        private void InitializeTabs()
        {
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Appearance = TabAppearance.FlatButtons,
                SizeMode = TabSizeMode.Fixed,
                ItemSize = new Size(140, 35),
                DrawMode = TabDrawMode.OwnerDrawFixed
            };

            tabControl.DrawItem += (sender, drawItemArgs) =>
            {
                var tabPage = tabControl.TabPages[drawItemArgs.Index];
                var tabRect = tabControl.GetTabRect(drawItemArgs.Index);
                var isSelected = tabControl.SelectedIndex == drawItemArgs.Index;

                using (var brush = new SolidBrush(isSelected ? Color.White : SecondaryColor))
                    drawItemArgs.Graphics.FillRectangle(brush, tabRect);

                using (var pen = new Pen(isSelected ? PrimaryColor : Color.LightGray))
                    drawItemArgs.Graphics.DrawRectangle(pen, tabRect);

                TextRenderer.DrawText(
                    drawItemArgs.Graphics,
                    tabPage.Text,
                    isSelected ? new Font(drawItemArgs.Font, FontStyle.Bold) : drawItemArgs.Font,
                    tabRect,
                    isSelected ? PrimaryColor : Color.DimGray,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
            };

            tabControl.TabPages.Add(CreateCustomerTab());
            tabControl.TabPages.Add(CreateVehicleTab());
            tabControl.TabPages.Add(CreateExtrasTab());
            tabControl.TabPages.Add(CreatePaymentTab());
            tabControl.TabPages.Add(CreateSummaryTab());

            this.Controls.Add(tabControl);
        }

        private TabPage CreateCustomerTab()
        {
            var tab = new TabPage("Customer 👤") { BackColor = Color.White };
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };

            var header = new Label
            {
                Text = $"{CustomerEmoji} Personal Information",
                Font = new Font("Segoe UI Emoji", 16, FontStyle.Bold),
                ForeColor = PrimaryColor,
                AutoSize = true,
                Location = new Point(0, 10)
            };

            var subheader = new Label
            {
                Text = "Please provide your personal details",
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(0, 45)
            };

            // First Name
            var lblFirstName = new Label
            {
                Text = "First Name*",
                Location = new Point(0, 90),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Regular)
            };
            txtFirstName = new TextBox
            {
                Location = new Point(200, 87),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI Emoji", 9.75f),
                Tag = "required"
            };

            // Last Name
            var lblLastName = new Label
            {
                Text = "Last Name*",
                Location = new Point(0, 150),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Regular)
            };
            txtSurname = new TextBox
            {
                Location = new Point(200, 147),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI Emoji", 9.75f),
                Tag = "required"
            };

            // Address
            var lblAddress = new Label
            {
                Text = $"{AddressEmoji} Address*",
                Location = new Point(0, 210),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Regular)
            };
            txtAddress = new TextBox
            {
                Location = new Point(200, 207),
                Size = new Size(300, 80),
                Multiline = true,
                Font = new Font("Segoe UI Emoji", 9.75f),
                Tag = "required"
            };

            // Age
            var lblAge = new Label
            {
                Text = $"{AgeEmoji} Age*",
                Location = new Point(0, 310),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Regular)
            };
            nudAge = new NumericUpDown
            {
                Location = new Point(200, 307),
                Size = new Size(100, 30),
                Minimum = 18,
                Maximum = 100,
                Font = new Font("Segoe UI Emoji", 9.75f),
                Tag = "required"
            };

            // Driving License
            chkDrivingLicense = new CheckBox
            {
                Text = $"{LicenseEmoji} I possess a valid driving license*",
                Location = new Point(200, 360),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9.75f),
                Tag = "required"
            };

            panel.Controls.Add(header);
            panel.Controls.Add(subheader);
            panel.Controls.Add(lblFirstName);
            panel.Controls.Add(txtFirstName);
            panel.Controls.Add(lblLastName);
            panel.Controls.Add(txtSurname);
            panel.Controls.Add(lblAddress);
            panel.Controls.Add(txtAddress);
            panel.Controls.Add(lblAge);
            panel.Controls.Add(nudAge);
            panel.Controls.Add(chkDrivingLicense);
            tab.Controls.Add(panel);

            return tab;
        }

        private TabPage CreateVehicleTab()
        {
            var tab = new TabPage($"Vehicle {CarEmoji}") { BackColor = Color.White };
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };

            var header = new Label
            {
                Text = $"{CarEmoji} Vehicle Selection",
                Font = new Font("Segoe UI Emoji", 16, FontStyle.Bold),
                ForeColor = PrimaryColor,
                AutoSize = true,
                Location = new Point(0, 10)
            };

            // Rental Days
            var lblDays = new Label
            {
                Text = $"{CalendarEmoji} Rental Days* (1-28)",
                Location = new Point(0, 60),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Regular)
            };
            nudDays = new NumericUpDown
            {
                Location = new Point(200, 57),
                Size = new Size(100, 30),
                Minimum = 1,
                Maximum = 28,
                Font = new Font("Segoe UI Emoji", 9.75f),
                Tag = "required"
            };

            // Car Type
            var lblCarType = new Label
            {
                Text = $"{CarEmoji} Vehicle Type*",
                Location = new Point(0, 120),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Regular)
            };
            cboCarType = new ComboBox
            {
                Location = new Point(200, 117),
                Size = new Size(300, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI Emoji", 9.75f),
                Tag = "required"
            };
            cboCarType.Items.AddRange(new[] {
                "City Car 🚗",
                "Family Car 👨‍👩‍👧‍👦",
                "Luxury Sedan 💎",
                "SUV 🚙",
                "Sports Car 🏎️"
            });

            // Fuel Type
            var lblFuelType = new Label
            {
                Text = $"{FuelEmoji} Fuel Type*",
                Location = new Point(0, 180),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Regular)
            };
            cboFuelType = new ComboBox
            {
                Location = new Point(200, 177),
                Size = new Size(300, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI Emoji", 9.75f),
                Tag = "required"
            };
            cboFuelType.Items.AddRange(new[] {
                "Petrol ⛽",
                "Diesel 🛢️",
                "Hybrid 🔋",
                "Electric ⚡"
            });

            panel.Controls.Add(header);
            panel.Controls.Add(lblDays);
            panel.Controls.Add(nudDays);
            panel.Controls.Add(lblCarType);
            panel.Controls.Add(cboCarType);
            panel.Controls.Add(lblFuelType);
            panel.Controls.Add(cboFuelType);
            tab.Controls.Add(panel);

            return tab;
        }

        private TabPage CreateExtrasTab()
        {
            var tab = new TabPage("Extras ✨") { BackColor = Color.White };
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };

            var header = new Label
            {
                Text = "✨ Additional Services",
                Font = new Font("Segoe UI Emoji", 16, FontStyle.Bold),
                ForeColor = PrimaryColor,
                AutoSize = true,
                Location = new Point(0, 10)
            };

            var subheader = new Label
            {
                Text = "Enhance your rental experience with these premium options",
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(0, 45)
            };

            // Create a common style for extra option panels
            Action<Panel> stylePanel = (pnl) => {
                pnl.BackColor = Color.White;
                pnl.BorderStyle = BorderStyle.FixedSingle;
                pnl.Cursor = Cursors.Hand;
                pnl.Padding = new Padding(15);
                pnl.Margin = new Padding(0, 0, 0, 15);
            };

            // Unlimited Mileage Panel
            var pnlUnlimitedMileage = new Panel
            {
                Location = new Point(0, 90),
                Size = new Size(600, 90),
                Tag = "unlimited_mileage"
            };
            stylePanel(pnlUnlimitedMileage);

            // Custom checkbox with better styling
            var chkUnlimitedMileageIndicator = new Panel
            {
                Size = new Size(24, 24),
                Location = new Point(550, 33),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            chkUnlimitedMileage = new CheckBox
            {
                Appearance = Appearance.Normal,
                Size = new Size(24, 24),
                Location = new Point(550, 33),
                BackColor = Color.White,
                Checked = false
            };

            var lblUnlimitedMileage = new Label
            {
                Text = "∞ Unlimited Mileage",
                Location = new Point(20, 15),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 12, FontStyle.Bold),
                ForeColor = DarkTextColor
            };

            var lblUnlimitedPrice = new Label
            {
                Text = "+£10 per day",
                Location = new Point(20, 40),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 10, FontStyle.Bold),
                ForeColor = AccentColor
            };

            var lblUnlimitedDesc = new Label
            {
                Text = "Remove all mileage restrictions for your trip",
                Location = new Point(20, 60),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9),
                ForeColor = Color.Gray
            };

            pnlUnlimitedMileage.Controls.Add(chkUnlimitedMileageIndicator);
            pnlUnlimitedMileage.Controls.Add(chkUnlimitedMileage);
            pnlUnlimitedMileage.Controls.Add(lblUnlimitedMileage);
            pnlUnlimitedMileage.Controls.Add(lblUnlimitedPrice);
            pnlUnlimitedMileage.Controls.Add(lblUnlimitedDesc);

            // Breakdown Cover Panel
            var pnlBreakdownCover = new Panel
            {
                Location = new Point(0, 195),
                Size = new Size(600, 90),
                Tag = "breakdown_cover"
            };
            stylePanel(pnlBreakdownCover);

            var chkBreakdownCoverIndicator = new Panel
            {
                Size = new Size(24, 24),
                Location = new Point(550, 33),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            chkBreakdownCover = new CheckBox
            {
                Appearance = Appearance.Normal,
                Size = new Size(24, 24),
                Location = new Point(550, 33),
                BackColor = Color.White,
                Checked = false
            };

            var lblBreakdownCover = new Label
            {
                Text = "🛠️ 24/7 Breakdown Cover",
                Location = new Point(20, 15),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 12, FontStyle.Bold),
                ForeColor = DarkTextColor
            };

            var lblBreakdownPrice = new Label
            {
                Text = "+£5 per day",
                Location = new Point(20, 40),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 10, FontStyle.Bold),
                ForeColor = AccentColor
            };

            var lblBreakdownDesc = new Label
            {
                Text = "24-hour roadside assistance included",
                Location = new Point(20, 60),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9),
                ForeColor = Color.Gray
            };

            pnlBreakdownCover.Controls.Add(chkBreakdownCoverIndicator);
            pnlBreakdownCover.Controls.Add(chkBreakdownCover);
            pnlBreakdownCover.Controls.Add(lblBreakdownCover);
            pnlBreakdownCover.Controls.Add(lblBreakdownPrice);
            pnlBreakdownCover.Controls.Add(lblBreakdownDesc);

            // Event handlers for both panels
            Action<Panel, CheckBox, Panel> setupPanelEvents = (pnl, chk, indicator) =>
            {
                // Click handler for the panel
                pnl.Click += (s, panelClickArgs) => {
                    chk.Checked = !chk.Checked;
                    indicator.BackColor = chk.Checked ? AccentColor : Color.White;
                    pnl.BackColor = chk.Checked ? Color.FromArgb(240, 248, 255) : Color.White;
                };

                // Click handlers for all child controls
                foreach (Control ctrl in pnl.Controls)
                {
                    ctrl.Click += (s, ctrlClickArgs) => {
                        chk.Checked = !chk.Checked;
                        indicator.BackColor = chk.Checked ? AccentColor : Color.White;
                        pnl.BackColor = chk.Checked ? Color.FromArgb(240, 248, 255) : Color.White;
                    };
                }

                // Checkbox change handler
                chk.CheckedChanged += (s, checkChangedArgs) => {
                    indicator.BackColor = chk.Checked ? AccentColor : Color.White;
                    pnl.BackColor = chk.Checked ? Color.FromArgb(240, 248, 255) : Color.White;
                };
            };

            setupPanelEvents(pnlUnlimitedMileage, chkUnlimitedMileage, chkUnlimitedMileageIndicator);
            setupPanelEvents(pnlBreakdownCover, chkBreakdownCover, chkBreakdownCoverIndicator);

            // Hover effects - Professional implementation
            Action<Panel> setupHoverEffects = (pnl) =>
            {
                pnl.MouseEnter += (s, mouseEnterArgs) => {
                    using (var g = pnl.CreateGraphics())
                    {
                        ControlPaint.DrawBorder(g, pnl.ClientRectangle,
                            PrimaryColor, 2, ButtonBorderStyle.Solid,
                            PrimaryColor, 2, ButtonBorderStyle.Solid,
                            PrimaryColor, 2, ButtonBorderStyle.Solid,
                            PrimaryColor, 2, ButtonBorderStyle.Solid);
                    }
                };
                pnl.MouseLeave += (s, mouseLeaveArgs) => {
                    using (var g = pnl.CreateGraphics())
                    {
                        ControlPaint.DrawBorder(g, pnl.ClientRectangle,
                            Color.LightGray, 1, ButtonBorderStyle.Solid,
                            Color.LightGray, 1, ButtonBorderStyle.Solid,
                            Color.LightGray, 1, ButtonBorderStyle.Solid,
                            Color.LightGray, 1, ButtonBorderStyle.Solid);
                    }
                };
            };

            setupHoverEffects(pnlUnlimitedMileage);
            setupHoverEffects(pnlBreakdownCover);

            panel.Controls.Add(header);
            panel.Controls.Add(subheader);
            panel.Controls.Add(pnlUnlimitedMileage);
            panel.Controls.Add(pnlBreakdownCover);
            tab.Controls.Add(panel);

            return tab;
        }

        private TabPage CreatePaymentTab()
        {
            var tab = new TabPage($"Payment {PaymentEmoji}") { BackColor = Color.White };
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };

            var header = new Label
            {
                Text = $"{PaymentEmoji} Payment Information",
                Font = new Font("Segoe UI Emoji", 16, FontStyle.Bold),
                ForeColor = PrimaryColor,
                AutoSize = true,
                Location = new Point(0, 10)
            };

            var subheader = new Label
            {
                Text = $"{SecurityEmoji} Secure payment processing",
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(0, 45)
            };

            // Payment Method
            var lblPaymentMethod = new Label
            {
                Text = $"{PaymentEmoji} Payment Method*",
                Location = new Point(0, 90),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Regular)
            };
            cboPaymentMethod = new ComboBox
            {
                Location = new Point(200, 87),
                Size = new Size(300, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI Emoji", 9.75f),
                Tag = "required"
            };
            cboPaymentMethod.Items.AddRange(new[] {
                "Credit Card 💳",
                "Debit Card 🏦",
                "PayPal 🔵",
                "Bank Transfer 🏛️"
            });

            // Card Number (only shown for credit/debit cards)
            var lblCardNumber = new Label
            {
                Text = "Card Number*",
                Location = new Point(0, 140),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Regular),
                Visible = false
            };
            txtCardNumber = new TextBox
            {
                Location = new Point(200, 137),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI Emoji", 9.75f),
                Tag = "conditional",
                Visible = false
            };
            txtCardNumber.KeyPress += (sender, keyPressArgs) =>
            {
                if (!char.IsControl(keyPressArgs.KeyChar) && !char.IsDigit(keyPressArgs.KeyChar))
                {
                    keyPressArgs.Handled = true;
                }
            };

            // Expiry Date
            var lblExpiryDate = new Label
            {
                Text = "Expiry Date* (MM/YY)",
                Location = new Point(0, 190),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Regular),
                Visible = false
            };
            txtExpiryDate = new TextBox
            {
                Location = new Point(200, 187),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI Emoji", 9.75f),
                Tag = "conditional",
                Visible = false
            };

            // CVV
            var lblCVV = new Label
            {
                Text = "CVV*",
                Location = new Point(350, 190),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Regular),
                Visible = false
            };
            txtCVV = new TextBox
            {
                Location = new Point(400, 187),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI Emoji", 9.75f),
                Tag = "conditional",
                Visible = false,
                UseSystemPasswordChar = true
            };
            txtCVV.KeyPress += (sender, keyPressArgs) =>
            {
                if (!char.IsControl(keyPressArgs.KeyChar) && !char.IsDigit(keyPressArgs.KeyChar))
                {
                    keyPressArgs.Handled = true;
                }
            };

            // Security notice
            var lblSecurity = new Label
            {
                Text = $"{SecurityEmoji} Your payment information is encrypted and secure",
                Location = new Point(0, 250),
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 9, FontStyle.Italic),
                ForeColor = Color.Gray
            };

            // Add event handler after all controls are declared
            cboPaymentMethod.SelectedIndexChanged += (sender, selectionArgs) =>
            {
                bool showCardDetails = cboPaymentMethod.SelectedIndex <= 1; // Only for credit/debit cards
                lblCardNumber.Visible = showCardDetails;
                txtCardNumber.Visible = showCardDetails;
                lblExpiryDate.Visible = showCardDetails;
                txtExpiryDate.Visible = showCardDetails;
                lblCVV.Visible = showCardDetails;
                txtCVV.Visible = showCardDetails;
            };

            panel.Controls.Add(header);
            panel.Controls.Add(subheader);
            panel.Controls.Add(lblPaymentMethod);
            panel.Controls.Add(cboPaymentMethod);
            panel.Controls.Add(lblCardNumber);
            panel.Controls.Add(txtCardNumber);
            panel.Controls.Add(lblExpiryDate);
            panel.Controls.Add(txtExpiryDate);
            panel.Controls.Add(lblCVV);
            panel.Controls.Add(txtCVV);
            panel.Controls.Add(lblSecurity);
            tab.Controls.Add(panel);

            return tab;
        }

        private TabPage CreateSummaryTab()
        {
            var tab = new TabPage("Summary 📋") { BackColor = Color.White };
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };

            var header = new Label
            {
                Text = "📋 Booking Confirmation",
                Font = new Font("Segoe UI Emoji", 16, FontStyle.Bold),
                ForeColor = PrimaryColor,
                AutoSize = true,
                Location = new Point(0, 10)
            };

            rtbSummary = new RichTextBox
            {
                Location = new Point(0, 50),
                Size = new Size(800, 450),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ReadOnly = true,
                Font = new Font("Consolas", 10),
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            panel.Controls.Add(header);
            panel.Controls.Add(rtbSummary);
            tab.Controls.Add(panel);

            return tab;
        }

        private void InitializeNavigation()
        {
            var navPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                BackColor = Color.White,
                Padding = new Padding(20, 10, 20, 10)
            };

            // Cancel Button
            btnCancel = new Button
            {
                Text = "❌ Cancel",
                Size = new Size(120, 40),
                Location = new Point(20, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = WarningColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, cancelArgs) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            // Previous Button
            btnPrevious = new Button
            {
                Text = "⬅️ Previous",
                Size = new Size(120, 40),
                Location = new Point(150, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = SecondaryColor,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnPrevious.Click += (s, prevArgs) => Navigate(-1);

            // Next Button
            btnNext = new Button
            {
                Text = "Next ➡️",
                Size = new Size(120, 40),
                Location = new Point(280, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = PrimaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnNext.Click += (s, nextArgs) => Navigate(1);

            // Print Button
            btnPrint = new Button
            {
                Text = "🖨️ Print Summary",
                Size = new Size(140, 40),
                Location = new Point(410, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = HighlightColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false
            };
            btnPrint.Click += BtnPrint_Click;

            // View Bookings Button
            btnViewBookings = new Button
            {
                Text = $"{BookingsEmoji} View Bookings",
                Size = new Size(140, 40),
                Location = new Point(560, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = PurpleAccent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnViewBookings.Click += BtnViewBookings_Click;

            // Confirm Button
            btnConfirm = new Button
            {
                Text = "✅ Confirm Booking",
                Size = new Size(140, 40),
                Location = new Point(700, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = AccentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false
            };
            btnConfirm.Click += BtnConfirm_Click;

            navPanel.Controls.Add(btnCancel);
            navPanel.Controls.Add(btnPrevious);
            navPanel.Controls.Add(btnNext);
            navPanel.Controls.Add(btnPrint);
            navPanel.Controls.Add(btnViewBookings);
            navPanel.Controls.Add(btnConfirm);
            this.Controls.Add(navPanel);
        }

        private void Navigate(int direction)
        {
            try
            {
                if (direction > 0 && !ValidateCurrentTab()) return;

                int newIndex = tabControl.SelectedIndex + direction;
                if (newIndex >= 0 && newIndex < tabControl.TabCount)
                {
                    tabControl.SelectedIndex = newIndex;
                    UpdateNavigationButtons(newIndex);

                    if (newIndex == tabControl.TabCount - 1)
                    {
                        UpdateSummary();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error navigating: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateNavigationButtons(int tabIndex)
        {
            btnPrevious.Enabled = tabIndex > 0;
            btnNext.Visible = tabIndex < tabControl.TabCount - 1;
            btnPrint.Visible = tabIndex == tabControl.TabCount - 1;
            btnConfirm.Visible = tabIndex == tabControl.TabCount - 1;
        }

        private bool ValidateCurrentTab()
        {
            try
            {
                switch (tabControl.SelectedIndex)
                {
                    case 0: // Customer
                        if (string.IsNullOrWhiteSpace(txtFirstName.Text))
                        {
                            ShowError("Please enter first name", txtFirstName);
                            return false;
                        }
                        if (string.IsNullOrWhiteSpace(txtSurname.Text))
                        {
                            ShowError("Please enter last name", txtSurname);
                            return false;
                        }
                        if (string.IsNullOrWhiteSpace(txtAddress.Text))
                        {
                            ShowError("Please enter address", txtAddress);
                            return false;
                        }
                        if (!chkDrivingLicense.Checked)
                        {
                            ShowError("Driving license is required", chkDrivingLicense);
                            return false;
                        }
                        return true;

                    case 1: // Vehicle
                        if (cboCarType.SelectedIndex == -1)
                        {
                            ShowError("Please select a vehicle type", cboCarType);
                            return false;
                        }
                        if (cboFuelType.SelectedIndex == -1)
                        {
                            ShowError("Please select a fuel type", cboFuelType);
                            return false;
                        }
                        return true;

                    case 3: // Payment
                        if (cboPaymentMethod.SelectedIndex == -1)
                        {
                            ShowError("Please select a payment method", cboPaymentMethod);
                            return false;
                        }

                        // Validate card details if credit/debit card selected
                        if (cboPaymentMethod.SelectedIndex <= 1) // Credit/Debit card
                        {
                            if (string.IsNullOrWhiteSpace(txtCardNumber.Text))
                            {
                                ShowError("Please enter card number", txtCardNumber);
                                return false;
                            }
                            if (txtCardNumber.Text.Replace(" ", "").Length != 16)
                            {
                                ShowError("Card number must be 16 digits", txtCardNumber);
                                return false;
                            }
                            if (string.IsNullOrWhiteSpace(txtExpiryDate.Text))
                            {
                                ShowError("Please enter expiry date", txtExpiryDate);
                                return false;
                            }
                            if (!System.Text.RegularExpressions.Regex.IsMatch(txtExpiryDate.Text, @"^(0[1-9]|1[0-2])\/?([0-9]{2})$"))
                            {
                                ShowError("Invalid expiry date (MM/YY)", txtExpiryDate);
                                return false;
                            }
                            if (string.IsNullOrWhiteSpace(txtCVV.Text))
                            {
                                ShowError("Please enter CVV", txtCVV);
                                return false;
                            }
                            if (txtCVV.Text.Length < 3 || txtCVV.Text.Length > 4)
                            {
                                ShowError("CVV must be 3-4 digits", txtCVV);
                                return false;
                            }
                        }
                        return true;

                    default:
                        return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Validation error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void ShowError(string message, Control control)
        {
            try
            {
                var toolTip = new ToolTip
                {
                    ToolTipIcon = ToolTipIcon.Error,
                    IsBalloon = true,
                    ToolTipTitle = "Validation Error ❌",
                    ForeColor = Color.Red
                };
                toolTip.Show(message, control, 0, control.Height, 2000);
                control.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error showing validation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateSummary()
        {
            try
            {
                // Collect all data
                CustomerName = $"{txtFirstName.Text} {txtSurname.Text}";
                CustomerAddress = txtAddress.Text;
                CustomerAge = (int)nudAge.Value;
                HasDrivingLicense = chkDrivingLicense.Checked;
                Duration = (int)nudDays.Value;
                CarType = cboCarType.SelectedItem?.ToString() ?? "";
                FuelType = cboFuelType.SelectedItem?.ToString() ?? "";
                UnlimitedMileage = chkUnlimitedMileage.Checked;
                BreakdownCover = chkBreakdownCover.Checked;
                PaymentMethod = cboPaymentMethod.SelectedItem?.ToString() ?? "";
                CardNumber = txtCardNumber.Visible ? new string('*', 12) + txtCardNumber.Text.Substring(txtCardNumber.Text.Length - 4) : "N/A";
                ExpiryDate = txtExpiryDate.Visible ? txtExpiryDate.Text : "N/A";
                CVV = txtCVV.Visible ? "***" : "N/A";
                BookingDate = DateTime.Now;

                // Calculate pricing
                CalculatePricing();

                // Build summary text with emojis
                var sb = new StringBuilder();
                sb.AppendLine("🚗 CAR RENTAL BOOKING CONFIRMATION 🚗");
                sb.AppendLine("====================================");
                sb.AppendLine();
                sb.AppendLine($"{CustomerEmoji} CUSTOMER: {CustomerName}");
                sb.AppendLine($"{AgeEmoji} AGE: {CustomerAge}");
                sb.AppendLine($"{AddressEmoji} ADDRESS: {CustomerAddress.Replace("\n", ", ")}");
                sb.AppendLine($"{LicenseEmoji} DRIVING LICENSE: {(HasDrivingLicense ? CheckEmoji + " Valid" : CrossEmoji + " Missing")}");
                sb.AppendLine();
                sb.AppendLine($"{CarEmoji} VEHICLE DETAILS:");
                sb.AppendLine($"- Type: {CarType}");
                sb.AppendLine($"- Fuel: {FuelType}");
                sb.AppendLine($"- {CalendarEmoji} Duration: {Duration} days");
                sb.AppendLine();
                sb.AppendLine("✨ EXTRAS:");
                sb.AppendLine(UnlimitedMileage ? $"- {CheckEmoji} Unlimited Mileage (+£10/day)" : $"- {CrossEmoji} Standard Mileage");
                sb.AppendLine(BreakdownCover ? $"- {CheckEmoji} 24/7 Breakdown Cover (+£5/day)" : $"- {CrossEmoji} No Breakdown Cover");
                sb.AppendLine();
                sb.AppendLine($"{PaymentEmoji} PAYMENT:");
                sb.AppendLine($"- Method: {PaymentMethod}");
                if (cboPaymentMethod.SelectedIndex <= 1) // Credit/Debit card
                {
                    sb.AppendLine($"- Card: {CardNumber}");
                    sb.AppendLine($"- Expires: {ExpiryDate}");
                }
                sb.AppendLine();
                sb.AppendLine($"{MoneyEmoji} TOTAL PRICE: £{TotalPrice:0.00}");
                sb.AppendLine();
                sb.AppendLine($"{SecurityEmoji} Your payment information is secure and encrypted");
                sb.AppendLine();
                sb.AppendLine("✅ Thank you for your booking!");

                rtbSummary.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating summary: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculatePricing()
        {
            try
            {
                decimal basePrice = Duration * 50; // £50 per day base rate

                // Vehicle type premiums
                decimal typePremium = 0;
                switch (CarType.Split(' ')[0]) // Get just the type without emoji
                {
                    case "City":
                        typePremium = 0;
                        break;
                    case "Family":
                        typePremium = 25;
                        break;
                    case "Luxury":
                        typePremium = 75;
                        break;
                    case "SUV":
                        typePremium = 60;
                        break;
                    case "Sports":
                        typePremium = 100;
                        break;
                }

                // Fuel type adjustments
                decimal fuelAdjustment = 0;
                switch (FuelType.Split(' ')[0]) // Get just the type without emoji
                {
                    case "Diesel":
                        fuelAdjustment = -10; // Diesel is cheaper
                        break;
                    case "Hybrid":
                        fuelAdjustment = 15;
                        break;
                    case "Electric":
                        fuelAdjustment = 20;
                        break;
                    default: // Petrol
                        fuelAdjustment = 0;
                        break;
                }

                // Extras
                decimal extrasCost = 0;
                if (UnlimitedMileage) extrasCost += 10 * Duration;
                if (BreakdownCover) extrasCost += 5 * Duration;

                TotalPrice = basePrice + typePremium + fuelAdjustment + extrasCost;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error calculating price: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                TotalPrice = 0;
            }
        }

        private void BtnPrint_Click(object sender, EventArgs printArgs)
        {
            try
            {
                var printDoc = new PrintDocument();
                printDoc.PrintPage += (s, printPageArgs) =>
                {
                    try
                    {
                        var font = new Font("Arial", 12);
                        var brush = Brushes.Black;
                        float yPos = 50;

                        // Print header
                        printPageArgs.Graphics.DrawString("🚗 CAR RENTAL BOOKING CONFIRMATION 🚗",
                            new Font("Arial", 16, FontStyle.Bold), brush, 100, yPos);
                        yPos += 40;

                        // Print details
                        foreach (var line in rtbSummary.Text.Split('\n'))
                        {
                            printPageArgs.Graphics.DrawString(line, font, brush, 100, yPos);
                            yPos += 20;
                            if (yPos > printPageArgs.PageBounds.Height - 100)
                            {
                                printPageArgs.HasMorePages = true;
                                return;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error during printing: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                var printDialog = new PrintDialog
                {
                    Document = printDoc,
                    AllowSomePages = true
                };

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDoc.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnViewBookings_Click(object sender, EventArgs viewArgs)
        {
            var bookingsForm = new Form
            {
                Text = $"{BookingsEmoji} Confirmed Bookings",
                Size = new Size(900, 600),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                BackColor = Color.White
            };

            var tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Appearance = TabAppearance.FlatButtons
            };

            // Summary View Tab
            var summaryTab = new TabPage("Summary View");
            var rtbSummary = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Consolas", 10),
                ScrollBars = RichTextBoxScrollBars.Vertical,
                BackColor = Color.White
            };

            var sb = new StringBuilder();
            sb.AppendLine("🚗 CONFIRMED CAR RENTAL BOOKINGS 🚗");
            sb.AppendLine("===================================");
            sb.AppendLine($"Total Bookings: {confirmedBookings.Count}");
            sb.AppendLine($"Total Revenue: £{confirmedBookings.Sum(b => b.TotalPrice):0.00}");
            sb.AppendLine();
            sb.AppendLine();

            for (int i = 0; i < confirmedBookings.Count; i++)
            {
                var booking = confirmedBookings[i];
                sb.AppendLine($"Booking #{i + 1} - {booking.BookingDate:g}");
                sb.AppendLine($"Customer: {booking.CustomerName}");
                sb.AppendLine($"Vehicle: {booking.CarType} ({booking.FuelType})");
                sb.AppendLine($"Duration: {booking.Duration} days");
                sb.AppendLine($"Extras: {(booking.UnlimitedMileage ? "Unlimited Mileage " : "")}" +
                             $"{(booking.BreakdownCover ? "Breakdown Cover" : "")}");
                sb.AppendLine($"Total Price: £{booking.TotalPrice:0.00}");
                sb.AppendLine("-----------------------------------");
                sb.AppendLine();
            }

            rtbSummary.Text = sb.ToString();
            summaryTab.Controls.Add(rtbSummary);
            tabControl.TabPages.Add(summaryTab);

            // Detailed View Tab
            var detailedTab = new TabPage("Detailed View");
            var listView = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };

            listView.Columns.Add("ID", 50);
            listView.Columns.Add("Customer", 150);
            listView.Columns.Add("Vehicle", 120);
            listView.Columns.Add("Duration", 80);
            listView.Columns.Add("Extras", 150);
            listView.Columns.Add("Total", 80);
            listView.Columns.Add("Date", 120);

            foreach (var booking in confirmedBookings)
            {
                var extras = new List<string>();
                if (booking.UnlimitedMileage) extras.Add("Unlimited Mileage");
                if (booking.BreakdownCover) extras.Add("Breakdown Cover");

                var item = new ListViewItem((confirmedBookings.IndexOf(booking) + 1).ToString());
                item.SubItems.Add(booking.CustomerName);
                item.SubItems.Add(booking.CarType.Split(' ')[0]);
                item.SubItems.Add($"{booking.Duration} days");
                item.SubItems.Add(string.Join(", ", extras));
                item.SubItems.Add($"£{booking.TotalPrice:0.00}");
                item.SubItems.Add(booking.BookingDate.ToString("g"));
                listView.Items.Add(item);
            }

            detailedTab.Controls.Add(listView);
            tabControl.TabPages.Add(detailedTab);

            // Add export button
            var btnExport = new Button
            {
                Text = "💾 Export to CSV",
                Size = new Size(150, 40),
                Location = new Point(20, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = PrimaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Emoji", 9.75f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnExport.Click += (s, exportArgs) => ExportBookingsToCSV();

            var panel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = SecondaryColor
            };
            panel.Controls.Add(btnExport);

            bookingsForm.Controls.Add(tabControl);
            bookingsForm.Controls.Add(panel);
            bookingsForm.ShowDialog();
        }

        private void ExportBookingsToCSV()
        {
            try
            {
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv",
                    Title = "Export Bookings to CSV",
                    FileName = $"CarRentalBookings_{DateTime.Now:yyyyMMdd}.csv"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var csv = new StringBuilder();
                    // Add header
                    csv.AppendLine("ID,Customer Name,Vehicle Type,Fuel Type,Duration,Unlimited Mileage,Breakdown Cover,Total Price,Booking Date");

                    // Add data
                    for (int i = 0; i < confirmedBookings.Count; i++)
                    {
                        var booking = confirmedBookings[i];
                        csv.AppendLine($"\"{i + 1}\",\"{booking.CustomerName}\",\"{booking.CarType}\",\"{booking.FuelType}\",{booking.Duration},{booking.UnlimitedMileage},{booking.BreakdownCover},{booking.TotalPrice},\"{booking.BookingDate:g}\"");
                    }

                    System.IO.File.WriteAllText(saveFileDialog.FileName, csv.ToString());
                    MessageBox.Show("Bookings exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting bookings: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnConfirm_Click(object sender, EventArgs confirmArgs)
        {
            try
            {
                if (!ValidateCurrentTab()) return;

                var confirmResult = MessageBox.Show("Are you sure you want to confirm this booking?",
                                                 "Confirm Booking ✅",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    // Create a new booking instance with current data
                    var newBooking = new BookingForm
                    {
                        CustomerName = $"{txtFirstName.Text} {txtSurname.Text}",
                        CustomerAddress = txtAddress.Text,
                        CustomerAge = (int)nudAge.Value,
                        HasDrivingLicense = chkDrivingLicense.Checked,
                        Duration = (int)nudDays.Value,
                        CarType = cboCarType.SelectedItem?.ToString() ?? "",
                        FuelType = cboFuelType.SelectedItem?.ToString() ?? "",
                        UnlimitedMileage = chkUnlimitedMileage.Checked,
                        BreakdownCover = chkBreakdownCover.Checked,
                        PaymentMethod = cboPaymentMethod.SelectedItem?.ToString() ?? "",
                        CardNumber = txtCardNumber.Visible ? new string('*', 12) + txtCardNumber.Text.Substring(txtCardNumber.Text.Length - 4) : "N/A",
                        ExpiryDate = txtExpiryDate.Visible ? txtExpiryDate.Text : "N/A",
                        CVV = txtCVV.Visible ? "***" : "N/A",
                        TotalPrice = this.TotalPrice,
                        BookingDate = DateTime.Now
                    };

                    // Add to confirmed bookings
                    confirmedBookings.Add(newBooking);

                    MessageBox.Show("Booking confirmed successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error confirming booking: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}