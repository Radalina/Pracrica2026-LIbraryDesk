using System;
using System.Drawing;
using System.IO;
using System.Drawing.Drawing2D;
using Library.Models;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Library.Forms
{
    public partial class AdminForm : Form
    {
        private string _currentPage = "Dashboard";
        private Services.IUserService _userService;
        private Services.ICatalogService _catalogService;
        private Services.SettingsService _settingsService;
        private Panel? _footerPanel;
        // search text coming from the header search box
        private string _searchQuery = "";
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public AdminForm()
        {
            InitializeComponent();
            _catalogService = new Services.CatalogService();
            _userService = new Services.UserService();
            _settingsService = new Services.SettingsService();
            SetupFooter("Administrator");
            SetupTitleBar();
            SetupSidebar();

            // apply persisted theme (language used by L() helper)
            try { ApplyTheme(_settingsService.Get().Theme); } catch { }
            RenderDashboard();

            // Activăm mutarea ferestrei
            this.panelHeader.MouseDown += (s, e) => {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(this.Handle, 0xA1, 0x2, 0);
                }
            };
        }

        private void ApplyTheme(string theme)
        {
            bool light = string.Equals(theme, "Light", StringComparison.OrdinalIgnoreCase);
            Color primary = Color.FromArgb(72, 105, 242);
            Color page = light ? Color.FromArgb(244, 247, 252) : Color.FromArgb(15, 23, 42);
            Color header = light ? Color.White : Color.FromArgb(24, 34, 56);
            Color sidebar = light ? Color.FromArgb(18, 24, 42) : Color.FromArgb(11, 18, 32);
            Color card = light ? Color.White : Color.FromArgb(30, 41, 59);
            Color text = light ? Color.FromArgb(31, 41, 55) : Color.FromArgb(241, 245, 249);
            Color muted = light ? Color.FromArgb(107, 114, 128) : Color.FromArgb(148, 163, 184);

            // base panels
            this.BackColor = page;
            panelHeader.BackColor = header;
            panelSidebar.BackColor = sidebar;
            panelContent.BackColor = page;
            if (_footerPanel != null)
            {
                _footerPanel.BackColor = header;
                foreach (Control c in _footerPanel.Controls)
                {
                    if (c is Label lbl && !lbl.Text.Contains("Conectat"))
                    {
                        lbl.ForeColor = muted;
                    }
                }
            }

            // apply to all child controls to ensure text is visible
            void ApplyToControl(Control c)
            {
                // Labels
                if (c is Label)
                {
                    c.ForeColor = c.Parent == panelSidebar ? Color.White : text;
                }
                else if (c is Button btn)
                {
                    btn.ForeColor = Color.White;
                    // keep primary-looking buttons colored
                    if (btn.BackColor == Color.FromArgb(80, 120, 200) || btn.BackColor == Color.FromArgb(60, 160, 210) || btn.BackColor == Color.FromArgb(60, 90, 170) || btn.BackColor == primary)
                    {
                        btn.BackColor = primary;
                    }
                    else
                    {
                        btn.BackColor = c.Parent == panelSidebar ? sidebar : (light ? Color.FromArgb(232, 238, 250) : Color.FromArgb(51, 65, 85));
                        btn.ForeColor = c.Parent == panelSidebar ? Color.FromArgb(203, 213, 225) : text;
                    }
                }
                else if (c is TextBox tb)
                {
                    tb.ForeColor = text;
                    tb.BackColor = light ? Color.White : Color.FromArgb(51, 65, 85);
                }
                else if (c is ComboBox cb)
                {
                    cb.ForeColor = text;
                    cb.BackColor = light ? Color.White : Color.FromArgb(51, 65, 85);
                }
                else if (c is CheckBox ch)
                {
                    ch.ForeColor = text;
                }
                else if (c is NumericUpDown nu)
                {
                    nu.ForeColor = text;
                    nu.BackColor = light ? Color.White : Color.FromArgb(51, 65, 85);
                }
                else if (c is DataGridView dgv)
                {
                    dgv.BackgroundColor = card;
                    dgv.ForeColor = text;
                    dgv.GridColor = light ? Color.FromArgb(226, 232, 240) : Color.FromArgb(51, 65, 85);
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = primary;
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.DefaultCellStyle.BackColor = card;
                    dgv.DefaultCellStyle.ForeColor = text;
                    dgv.DefaultCellStyle.SelectionBackColor = primary;
                    dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                }
                else if (c is Panel p && p != panelHeader && p != panelSidebar && p != panelContent)
                {
                    if (p.BackColor == Color.FromArgb(35, 45, 80) || p.BackColor == Color.FromArgb(32, 42, 68) || p.BackColor == Color.FromArgb(245, 246, 250))
                    {
                        p.BackColor = card;
                    }
                }

                // recurse
                foreach (Control child in c.Controls)
                    ApplyToControl(child);
            }

            ApplyToControl(this);
        }

        // Very small localization helper
        private string L(string key)
        {
            var lang = _settingsService?.Get().Language ?? "ro";
            return key switch
            {
                "menu_main" => lang == "en" ? "MAIN MENU" : "MENIU PRINCIPAL",
                "search_book_placeholder" => lang == "en" ? "Search book..." : "Caută carte...",
                "search_book_btn" => lang == "en" ? "Search" : "Caută carte",
                _ => key
            };
        }

        private void UpdateUserMonthlyBoxes(FlowLayoutPanel statsFlow, Models.User user)
        {
            // reset counts
            foreach (Control c in statsFlow.Controls)
            {
                var lbl = c.Controls.OfType<Label>().FirstOrDefault(x => x.Name.StartsWith("cnt"));
                if (lbl != null) lbl.Text = "0";
            }

            var books = _catalogService.GetAll().Where(b => b.IsBorrowed && b.BorrowedBy == user.FullName && b.DueDate.HasValue);
            foreach (var bk in books)
            {
                int m = bk.DueDate.Value.Month - 1; // 0-based
                if (m >= 0 && m < statsFlow.Controls.Count)
                {
                    var box = statsFlow.Controls[m];
                    var lbl = box.Controls.OfType<Label>().FirstOrDefault(x => x.Name.StartsWith("cnt"));
                    if (lbl != null) lbl.Text = (int.Parse(lbl.Text) + 1).ToString();
                }
            }
            }

        private void SetupTitleBar()
        {
            // Butoanele sunt poziționate relativ la marginea din DREAPTA (AnchorRight)
            AddControlBtn("✕", 1160, Color.FromArgb(231, 76, 60), () => Application.Exit());
            AddControlBtn("⬜", 1125, Color.FromArgb(100, 110, 150), () => {
                this.WindowState = (this.WindowState == FormWindowState.Maximized) ? FormWindowState.Normal : FormWindowState.Maximized;
            });
            AddControlBtn("—", 1090, Color.FromArgb(100, 110, 150), () => this.WindowState = FormWindowState.Minimized);

            Label lblTitle = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 41, 55),
                Location = new Point(18, 17),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitle);

            // Header search (căutare carte) lângă titlu
            TextBox txtHeaderSearch = new TextBox
            {
                Name = "txtHeaderSearch",
                PlaceholderText = "Caută carte...",
                Location = new Point(102, 13),
                Width = 150,
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            Button btnHeaderSearch = new Button
            {
                Name = "btnHeaderSearch",
                Text = "Cauta",
                Location = new Point(258, 12),
                Size = new Size(74, 28),
                BackColor = Color.FromArgb(238, 242, 255),
                ForeColor = Color.FromArgb(72, 105, 242),
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            btnHeaderSearch.FlatAppearance.BorderSize = 0;

            // execute search on click or Enter key
            btnHeaderSearch.Click += (s, e) => PerformHeaderSearch(txtHeaderSearch.Text);
            txtHeaderSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; PerformHeaderSearch(txtHeaderSearch.Text); } };

            panelHeader.Controls.Add(txtHeaderSearch);
            panelHeader.Controls.Add(btnHeaderSearch);

            Button btnQuickAdd = new Button
            {
                Text = "Adauga carte",
                Size = new Size(112, 28),
                Location = new Point(panelHeader.Width - 270, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(72, 105, 242),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnQuickAdd.FlatAppearance.BorderSize = 0;
            btnQuickAdd.Click += (s, e) =>
            {
                _currentPage = "Catalog";
                ShowCatalogPage();
            };
            panelHeader.Controls.Add(btnQuickAdd);
        }

        private void SetupFooter(string role)
        {
            _footerPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 48,
                BackColor = Color.White,
                Padding = new Padding(24, 0, 24, 0)
            };

            var status = new Label
            {
                Text = "●  Conectat",
                Location = new Point(24, 16),
                Size = new Size(96, 18),
                ForeColor = Color.FromArgb(16, 185, 129),
                Font = new Font("Segoe UI", 8F)
            };
            var sep1 = CreateFooterSeparator(126);
            var ip = new Label
            {
                Text = $"IP: {LocalIpAddress()}",
                Location = new Point(144, 16),
                Size = new Size(150, 18),
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 8F)
            };
            var sep2 = CreateFooterSeparator(304);
            var roleLabel = new Label
            {
                Text = $"Rol: {role}",
                Location = new Point(322, 16),
                Size = new Size(170, 18),
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 8F)
            };
            var version = new Label
            {
                Text = "LibraryDesk v2.1.0   © 2024",
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(_footerPanel.Width - 224, 16),
                Size = new Size(200, 18),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 8F)
            };
            _footerPanel.Resize += (s, e) => version.Location = new Point(_footerPanel.Width - 224, 16);
            _footerPanel.Controls.AddRange(new Control[] { status, sep1, ip, sep2, roleLabel, version });
            Controls.Add(_footerPanel);
            _footerPanel.BringToFront();
        }

        private Panel CreateFooterSeparator(int x)
        {
            return new Panel
            {
                Location = new Point(x, 15),
                Size = new Size(1, 18),
                BackColor = Color.FromArgb(226, 232, 240)
            };
        }

        private void PerformHeaderSearch(string q)
        {
            _searchQuery = q?.Trim() ?? string.Empty;
            // open catalog page and let it apply the filter
            ShowCatalogPage();
        }

        // --- Helper pentru butoanele de control (X, [], _) ---
        private void AddControlBtn(string t, int x, Color hoverC, Action action)
        {
            Button b = new Button
            {
                Text = t,
                Size = new Size(35, 30),
                Location = new Point(x, 0), // Lipite de marginea de sus
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Arial", 9, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Right // CRUCIAL: rămân în dreapta la resize
            };
            b.BackColor = Color.White;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = hoverC;
            b.Click += (s, e) => action();
            panelHeader.Controls.Add(b);
        }

        private void SetupSidebar()
        {
            // Logo ld
            var brandLogo = new PictureBox
            {
                Location = new Point(10, 12),
                Size = new Size(156, 76),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Image = CreateBrandLogo(156, 76)
            };
            panelSidebar.Controls.Add(brandLogo);

            int startY = 98;
            AddMenuLabel("MENIU", startY);
            AddMenuBtn("Dashboard", startY + 24, true);
            AddMenuBtn("Catalog", startY + 68, false);
            AddMenuBtn("Users", startY + 112, false);
            AddMenuBtn("Settings", startY + 156, false);
            AddMenuBtn("Logout", startY + 200, false);

            // Set default admin name and create placeholder avatar with initials
            try
            {
                lblAdminName.Text = "Ana Popesscu";
            }
            catch { lblAdminName.Text = "Admin"; }

            // Create an initials avatar so it's visible immediately
            try
            {
                LoadAdminAvatar();
            }
            catch { }
        }

        private void LoadAdminAvatar()
        {
            pbAvatar.Image?.Dispose();
            var avatarPath = _settingsService?.Get().AdminAvatarPath;
            if (!string.IsNullOrWhiteSpace(avatarPath) && File.Exists(avatarPath))
            {
                using var image = Image.FromFile(avatarPath);
                pbAvatar.Image = new Bitmap(image, pbAvatar.Size);
            }
            else
            {
                pbAvatar.Image = CreateInitialsAvatar(lblAdminName.Text, pbAvatar.Width);
            }

            var path = new GraphicsPath();
            path.AddEllipse(0, 0, pbAvatar.Width, pbAvatar.Height);
            pbAvatar.Region = new Region(path);
        }

        private Bitmap CreateInitialsAvatar(string name, int size)
        {
            string initials = "";
            if (!string.IsNullOrWhiteSpace(name))
            {
                var parts = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1) initials = parts[0].Substring(0, 1).ToUpper();
                else initials = (parts[0].Substring(0, 1) + parts[1].Substring(0, 1)).ToUpper();
            }
            if (string.IsNullOrEmpty(initials)) initials = "A";

            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (Brush b = new SolidBrush(Color.FromArgb(46, 204, 113)))
                {
                    g.FillEllipse(b, 0, 0, size - 1, size - 1);
                }
                using (Font f = new Font("Segoe UI", size / 2.5f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (Brush fb = new SolidBrush(Color.White))
                {
                    var textSize = g.MeasureString(initials, f);
                    g.DrawString(initials, f, fb, (size - textSize.Width) / 2f, (size - textSize.Height) / 2f);
                }
            }
            return bmp;
        }

        private Bitmap CreateBrandLogo(int width, int height)
        {
            var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.Transparent);

            var yellow = Color.FromArgb(255, 196, 0);
            using var pen = new Pen(yellow, 2.1F);
            int iconX = (width - 54) / 2;
            int iconY = 8;
            var leftPage = new Rectangle(iconX + 5, iconY + 2, 21, 26);
            var rightPage = new Rectangle(iconX + 29, iconY + 2, 21, 26);
            graphics.DrawRectangle(pen, leftPage);
            graphics.DrawRectangle(pen, rightPage);
            graphics.DrawLine(pen, iconX + 28, iconY + 4, iconX + 28, iconY + 32);
            graphics.DrawLine(pen, iconX + 2, iconY + 31, iconX + 54, iconY + 31);

            using var brush = new SolidBrush(yellow);
            using var font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            var text = "LibraryDesk";
            var textSize = graphics.MeasureString(text, font);
            graphics.DrawString(text, font, brush, (width - textSize.Width) / 2, 42);
            return bitmap;
        }

        private void SetupDashboard()
        {
            // Cardurile de statistici (Păstrate din cerința ta)
            AddStatCard("Cărți Totale", "1,284", "↑ 12 luna aceasta", Color.FromArgb(46, 204, 113));
            AddStatCard("Cititori Activi", "342", "În creștere", Color.FromArgb(52, 152, 219));
            AddStatCard("Împrumuturi", "47", "În curs", Color.FromArgb(241, 194, 50));
            AddStatCard("Restanțieri", "8", "Necesită atenție", Color.FromArgb(231, 76, 60));
        }

        private void SetupBorrowedBooks()
        {
            // Section container (below flowStats)
            Panel borrowedSection = new Panel { Dock = DockStyle.Top, Height = 220, Padding = new Padding(20, 10, 20, 10) };

            Label lblSection = new Label
            {
                Text = "Cărți împrumutate acum",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(4, 6)
            };
            borrowedSection.Controls.Add(lblSection);

            FlowLayoutPanel flowBorrowed = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 170,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                Location = new Point(0, 36)
            };

            // sample borrowed books
            AddBorrowedBook(flowBorrowed, "Moromeții", "Marin Preda", new DateTime(DateTime.Today.Year, 5, 9));
            AddBorrowedBook(flowBorrowed, "Enigma Otiliei", "G. Călinescu", new DateTime(DateTime.Today.Year, 5, 13));
            AddBorrowedBook(flowBorrowed, "Luceafărul", "Mihai Eminescu", new DateTime(DateTime.Today.Year, 5, 19));

            borrowedSection.Controls.Add(flowBorrowed);
            panelContent.Controls.Add(borrowedSection);
            // ensure borrowedSection sits under flowStats (flowStats is Dock.Top and was added earlier)
            borrowedSection.BringToFront();
        }

        private void AddBorrowedBook(FlowLayoutPanel container, string title, string author, DateTime dueDate)
        {
            int days = (dueDate.Date - DateTime.Today).Days;
            string daysText = days >= 0 ? $"{days} zile rămase" : $"expirat {Math.Abs(days)} zile";

            Panel card = new Panel { Size = new Size(260, 120), BackColor = Color.FromArgb(255, 255, 255), Margin = new Padding(10, 10, 10, 10) };
            card.BackColor = Color.FromArgb(245, 246, 250);

            // small thumbnail placeholder
            Panel thumb = new Panel { Size = new Size(60, 80), Location = new Point(12, 16), BackColor = Color.FromArgb(220, 220, 220) };
            card.Controls.Add(thumb);

            Label lblTitle = new Label { Text = title, Location = new Point(84, 12), ForeColor = Color.FromArgb(40, 40, 40), Font = new Font("Segoe UI", 9F, FontStyle.Bold), AutoSize = false, Size = new Size(160, 22) };
            card.Controls.Add(lblTitle);

            Label lblAuthor = new Label { Text = author, Location = new Point(84, 36), ForeColor = Color.FromArgb(120, 120, 120), Font = new Font("Segoe UI", 8F), AutoSize = true };
            card.Controls.Add(lblAuthor);

            Label lblDue = new Label { Text = $"Scadență {dueDate:dd MMM yyyy}", Location = new Point(84, 60), ForeColor = Color.FromArgb(100, 100, 100), Font = new Font("Segoe UI", 8F), AutoSize = true };
            card.Controls.Add(lblDue);

            Label lblDays = new Label { Text = daysText, Location = new Point(84, 80), ForeColor = days <= 3 ? Color.FromArgb(231, 76, 60) : Color.FromArgb(46, 204, 113), Font = new Font("Segoe UI", 8F, FontStyle.Bold), AutoSize = true };
            card.Controls.Add(lblDays);

            container.Controls.Add(card);
        }

        private void DrawLineChart(System.Drawing.Graphics g, System.Drawing.Rectangle rect, double[] s1, double[] s2, string[] labels)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(45, 55, 95));
            int left = rect.Left + 40;
            int right = rect.Right - 20;
            int top = rect.Top + 10;
            int bottom = rect.Bottom - 30;

            // draw grid lines
            using (var pen = new Pen(Color.FromArgb(60, 70, 90)))
            {
                for (int i = 0; i <= 4; i++)
                {
                    int y = top + (bottom - top) * i / 4;
                    g.DrawLine(pen, left, y, right, y);
                }
            }

            int points = Math.Min(s1.Length, labels.Length);
            if (points <= 0) return;
            double maxVal = Math.Max(1, Math.Max(s1.Max(), s2.Max()));

            PointF[] pts1 = new PointF[points];
            PointF[] pts2 = new PointF[points];
            for (int i = 0; i < points; i++)
            {
                float x = left + (right - left) * i / (float)(points - 1);
                float y1 = bottom - (float)( (s1[i] / maxVal) * (bottom - top));
                float y2 = bottom - (float)( (s2[i] / maxVal) * (bottom - top));
                pts1[i] = new PointF(x, y1);
                pts2[i] = new PointF(x, y2);
            }

            using (var pen1 = new Pen(Color.FromArgb(100, 150, 220), 2)) g.DrawLines(pen1, pts1);
            using (var pen2 = new Pen(Color.FromArgb(120, 200, 170), 2)) g.DrawLines(pen2, pts2);

            // draw markers
            using (var b1 = new SolidBrush(Color.FromArgb(100, 150, 220)))
            using (var b2 = new SolidBrush(Color.FromArgb(120, 200, 170)))
            {
                for (int i = 0; i < points; i++)
                {
                    g.FillEllipse(b1, pts1[i].X - 3, pts1[i].Y - 3, 6, 6);
                    g.FillEllipse(b2, pts2[i].X - 3, pts2[i].Y - 3, 6, 6);
                }
            }

            // labels
            for (int i = 0; i < points; i++)
            {
                var sz = g.MeasureString(labels[i], this.Font);
                float x = pts1[i].X - sz.Width / 2;
                g.DrawString(labels[i], this.Font, Brushes.LightGray, x, bottom + 4);
            }
        }

        private void SetupRecommendations()
        {
            // recommendations panel under borrowed books
            Panel recSection = new Panel { Dock = DockStyle.Top, Height = 140, Padding = new Padding(20, 10, 20, 10) };
            Label lblRec = new Label
            {
                Text = "Recomandate pentru tine",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(4, 6)
            };
            recSection.Controls.Add(lblRec);

            FlowLayoutPanel flowRec = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = false,
                Location = new Point(0, 36)
            };

            // sample recommendation cards
            AddRecommendationCard(flowRec, "Maitreyi", "Mircea Eliade", 4.8, true);
            AddRecommendationCard(flowRec, "Pădurea Spânzuraților", "Liviu Rebreanu", 4.6, true);
            // skipped "De ce iubesc" as requested

            recSection.Controls.Add(flowRec);
            panelContent.Controls.Add(recSection);
            recSection.BringToFront();
        }

        private void AddRecommendationCard(FlowLayoutPanel container, string title, string author, double rating, bool available)
        {
            Panel card = new Panel { Size = new Size(340, 80), BackColor = Color.FromArgb(255, 255, 255), Margin = new Padding(10, 10, 10, 10) };
            card.BackColor = Color.FromArgb(250, 250, 252);

            Panel thumb = new Panel { Size = new Size(48, 64), Location = new Point(12, 8), BackColor = Color.FromArgb(220, 220, 220) };
            card.Controls.Add(thumb);

            Label lblTitle = new Label { Text = title, Location = new Point(72, 8), ForeColor = Color.FromArgb(40, 40, 40), Font = new Font("Segoe UI", 9F, FontStyle.Bold), AutoSize = true };
            card.Controls.Add(lblTitle);
            Label lblAuthor = new Label { Text = author, Location = new Point(72, 30), ForeColor = Color.FromArgb(120, 120, 120), Font = new Font("Segoe UI", 8F), AutoSize = true };
            card.Controls.Add(lblAuthor);
            Label lblRating = new Label { Text = $"★ {rating}", Location = new Point(72, 48), ForeColor = Color.FromArgb(180, 160, 40), Font = new Font("Segoe UI", 8F), AutoSize = true };
            card.Controls.Add(lblRating);
            Label lblAvail = new Label { Text = available ? "Disponibilă" : "Indisponibilă", Location = new Point(150, 48), ForeColor = available ? Color.FromArgb(46, 204, 113) : Color.FromArgb(200, 60, 60), Font = new Font("Segoe UI", 8F), AutoSize = true };
            card.Controls.Add(lblAvail);

            container.Controls.Add(card);
        }

        private void AddMenuBtn(string text, int y, bool isActive)
        {
            Button b = new Button
            {
                Text = "   " + text,
                Size = new Size(152, 36),
                Location = new Point(14, y),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = isActive ? Color.FromArgb(72, 105, 242) : Color.Transparent,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 67);
            b.Tag = text;
            b.Click += MenuButton_Click;
            panelSidebar.Controls.Add(b);
        }

        private void MenuButton_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag)
            {
                _currentPage = tag;
                // highlight active
                foreach (Control c in panelSidebar.Controls)
                {
                    if (c is Button mb && mb.Tag is string)
                        mb.BackColor = Color.Transparent;
                }
                btn.BackColor = Color.FromArgb(72, 105, 242);

                switch (tag)
                {
                    case "Dashboard":
                        ShowDashboardPage();
                        break;
                    case "Catalog":
                        ShowCatalogPage();
                        break;
                    case "Users":
                        ShowUsersPage();
                        break;
                    case "Settings":
                        ShowSettingsPage();
                        break;
                    case "Logout":
                        Logout();
                        break;
                    default:
                        // for other items, just clear content for now
                        panelContent.Controls.Clear();
                        break;
                }
            }
        }

        private void ShowUsersPage()
        {
            panelContent.Controls.Clear();
            panelContent.BackColor = Color.FromArgb(244, 247, 252);
            Panel usersPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(244, 247, 252), Padding = new Padding(18) };

            // Top toolbar (search + add)
            Panel toolbar = new Panel { Height = 54, Dock = DockStyle.Top, BackColor = Color.FromArgb(244, 247, 252) };
            TextBox txtSearch = new TextBox { PlaceholderText = "Cauta utilizator...", Location = new Point(0, 12), Width = 300 };
            Button btnSearch = CreateSettingsButton("Cauta", 312, 10, 88);
            Button btnAdd = CreateSettingsButton("+ Adauga", 410, 10, 96);
            Button btnEdit = CreateSettingsButton("Editeaza", 516, 10, 96);
            Button btnDelete = CreateSettingsButton("Sterge", 622, 10, 86);
            btnDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnAdd.FlatAppearance.BorderSize = 0;
            toolbar.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnAdd, btnEdit, btnDelete });

            // Main split: grid left, details right
            SplitContainer split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = (int)(this.ClientSize.Width * 0.62), BackColor = Color.Transparent };

            // Data grid
            DataGridView dgv = new DataGridView { Dock = DockStyle.Top, Height = 330, BackgroundColor = Color.White, ForeColor = Color.FromArgb(15, 23, 42), AutoGenerateColumns = false };
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "Id", Width = 50 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nume și Prenume", DataPropertyName = "FullName", Width = 200 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Email / Username", DataPropertyName = "Email", Width = 180 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Rol", DataPropertyName = "Role", Width = 100 });
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            void LoadUsers(string filter = "")
            {
                var users = _userService.GetAll();
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    users = users.Where(u =>
                        (u.FullName ?? "").Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                        (u.Email ?? "").Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                        (u.Username ?? "").Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                        (u.Role ?? "").Contains(filter, StringComparison.OrdinalIgnoreCase));
                }
                dgv.DataSource = new System.ComponentModel.BindingList<Models.User>(new System.Collections.Generic.List<Models.User>(users));
            }
            LoadUsers();

            // Chart under the table: monthly status sample (custom drawn)
            Panel chart = new Panel { Dock = DockStyle.Bottom, Height = 180, BackColor = Color.White };
            double[] series1 = new double[] { 5, 35, 90, 45, 75, 30, 95 };
            double[] series2 = new double[] { 0, 65, 20, 55, 85, 40, 65 };
            string[] labels = new string[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul" };
            chart.Paint += (s, e) => DrawLineChart(e.Graphics, chart.ClientRectangle, series1, series2, labels);

            // Monthly stats boxes (shows counts per month) - sits between grid and chart
            FlowLayoutPanel statsFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(12), AutoScroll = false };
            for (int m = 0; m < labels.Length; m++)
            {
                Panel box = new Panel { Size = new Size(90, 56), BackColor = Color.FromArgb(250, 250, 252), Margin = new Padding(6) };
                Label lMonth = new Label { Text = labels[m], ForeColor = Color.FromArgb(100, 100, 100), Location = new Point(8, 6), AutoSize = true };
                Label lCount = new Label { Text = "0", ForeColor = Color.FromArgb(40, 40, 40), Font = new Font("Segoe UI", 12F, FontStyle.Bold), Location = new Point(8, 22), AutoSize = true, Name = "cnt" + m };
                box.Controls.AddRange(new Control[] { lMonth, lCount });
                statsFlow.Controls.Add(box);
            }

            // Details panel
            Panel details = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            PictureBox pb = new PictureBox { Size = new Size(72, 72), Location = new Point(12, 12), BackColor = Color.FromArgb(46, 204, 113) };
            Label lblName = new Label { Text = "Nume Utilizator", ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(96, 18), Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true };
            Label lblCurrent = new Label { Text = "Carti imprumutate: 0", ForeColor = Color.FromArgb(22, 163, 74), Location = new Point(96, 44), AutoSize = true };
            Button btnHistory = new Button { Text = "Istoric imprumuturi", Location = new Point(12, 100), Size = new Size(140, 30), BackColor = Color.FromArgb(72, 105, 242), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnHistory.FlatAppearance.BorderSize = 0;

            details.Controls.AddRange(new Control[] { pb, lblName, lblCurrent, btnHistory });

            split.Panel1.Controls.Add(dgv);
            split.Panel1.Controls.Add(statsFlow);
            split.Panel1.Controls.Add(chart);
            split.Panel2.Controls.Add(details);

            usersPanel.Controls.Add(split);
            usersPanel.Controls.Add(toolbar);

            // wire selection change
            dgv.SelectionChanged += (s, e) => {
                if (dgv.SelectedRows.Count > 0 && dgv.SelectedRows[0].DataBoundItem is Models.User u)
                {
                    lblName.Text = u.FullName;
                    // compute borrowed count from catalog
                    int borrowed = 0;
                    foreach (var b in _catalogService.GetAll()) if (b.IsBorrowed && b.BorrowedBy == u.FullName) borrowed++;
                    lblCurrent.Text = $"Cărți împrumutate: {borrowed}";
                    // update monthly stats boxes based on due date month (approximate)
                    UpdateUserMonthlyBoxes(statsFlow, u);
                }
            };

            btnSearch.Click += (s, e) => LoadUsers(txtSearch.Text.Trim());
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; LoadUsers(txtSearch.Text.Trim()); } };
            btnAdd.Click += (s, e) =>
            {
                var user = ShowUserEditor(null);
                if (user != null)
                {
                    _userService.Add(user);
                    LoadUsers(txtSearch.Text.Trim());
                }
            };
            btnEdit.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0 || dgv.SelectedRows[0].DataBoundItem is not Models.User selected)
                {
                    MessageBox.Show("Selecteaza un utilizator.", "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                var edited = ShowUserEditor(selected);
                if (edited != null)
                {
                    _userService.Update(edited);
                    LoadUsers(txtSearch.Text.Trim());
                }
            };
            btnDelete.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0 || dgv.SelectedRows[0].DataBoundItem is not Models.User selected)
                {
                    MessageBox.Show("Selecteaza un utilizator.", "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show($"Stergi utilizatorul '{selected.FullName}'?", "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _userService.Delete(selected.Id);
                    LoadUsers(txtSearch.Text.Trim());
                }
            };

            panelContent.Controls.Add(usersPanel);
        }

        private void ShowDashboardPage()
        {
            RenderDashboard();
        }

        private void RenderDashboard()
        {
            panelContent.Controls.Clear();
            panelContent.BackColor = Color.FromArgb(244, 247, 252);
            panelContent.Padding = new Padding(18);

            var books = _catalogService.GetAll().ToList();
            var users = _userService.GetAll().ToList();
            var borrowed = books.Where(b => b.IsBorrowed).ToList();
            var overdue = borrowed.Count(b => b.DueDate.HasValue && b.DueDate.Value.Date < DateTime.Today);

            var stats = new FlowLayoutPanel
            {
                Location = new Point(18, 16),
                Size = new Size(panelContent.ClientSize.Width - 36, 86),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                WrapContents = false
            };
            stats.Controls.Add(CreateAdminStatCard("Carti totale", books.Count.ToString(), "12% aceasta luna", Color.FromArgb(22, 163, 74)));
            stats.Controls.Add(CreateAdminStatCard("Cititori activi", users.Count.ToString(), "7 inregistrari noi", Color.FromArgb(22, 163, 74)));
            stats.Controls.Add(CreateAdminStatCard("Imprumuturi active", borrowed.Count.ToString(), "in curs", Color.FromArgb(249, 115, 22)));
            stats.Controls.Add(CreateAdminStatCard("Restante", overdue.ToString(), overdue == 0 ? "fara restante" : "necesita atentie", overdue == 0 ? Color.FromArgb(22, 163, 74) : Color.FromArgb(220, 38, 38)));
            panelContent.Controls.Add(stats);

            int leftWidth = Math.Max(440, (panelContent.ClientSize.Width - 56) / 2);
            int rightX = 28 + leftWidth + 18;
            int rightWidth = Math.Max(360, panelContent.ClientSize.Width - rightX - 18);

            var loansPanel = CreateDashboardPanel("Imprumuturi recente", new Point(18, 118), new Size(leftWidth, 278));
            var listY = 48;
            foreach (var book in borrowed.Take(7))
            {
                loansPanel.Controls.Add(CreateDashboardLoanRow(book, listY, leftWidth));
                listY += 32;
            }
            if (borrowed.Count == 0)
            {
                loansPanel.Controls.Add(CreateDashboardTextRow("Nu exista imprumuturi active", "Catalog liber", listY, leftWidth));
            }
            panelContent.Controls.Add(loansPanel);

            var activityPanel = CreateDashboardPanel("Activitate recenta", new Point(rightX, 118), new Size(rightWidth, 278));
            activityPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            var activityY = 48;
            foreach (var book in borrowed.Take(6))
            {
                activityPanel.Controls.Add(CreateActivityItem($"Carte nou imprumutata: {book.Title}", book.BorrowedBy ?? "Cititor", activityY, rightWidth));
                activityY += 38;
            }
            if (borrowed.Count == 0)
            {
                activityPanel.Controls.Add(CreateActivityItem("Catalog actualizat", "Sistem", activityY, rightWidth));
            }
            panelContent.Controls.Add(activityPanel);

            var catalogPanel = CreateDashboardPanel("Catalog rapid", new Point(18, 414), new Size(panelContent.ClientSize.Width - 36, 150));
            catalogPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            var catalogFlow = new FlowLayoutPanel { Location = new Point(12, 44), Size = new Size(catalogPanel.Width - 24, 88), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, WrapContents = false, AutoScroll = true };
            foreach (var book in books.Take(5))
            {
                catalogFlow.Controls.Add(CreateCatalogMiniCard(book));
            }
            catalogPanel.Controls.Add(catalogFlow);
            panelContent.Controls.Add(catalogPanel);
        }

        private Control CreateAdminStatCard(string title, string value, string subtitle, Color accent)
        {
            var card = new Panel
            {
                Size = new Size(226, 74),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 12, 0),
                Padding = new Padding(12)
            };
            card.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(226, 232, 240));
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            card.Controls.Add(new Label { Text = title, Location = new Point(12, 8), Size = new Size(190, 16), ForeColor = Color.FromArgb(100, 116, 139), Font = new Font("Segoe UI", 7F) });
            card.Controls.Add(new Label { Text = value, Location = new Point(12, 25), Size = new Size(90, 24), ForeColor = Color.FromArgb(15, 23, 42), Font = new Font("Segoe UI", 15F, FontStyle.Bold) });
            card.Controls.Add(new Label { Text = subtitle, Location = new Point(12, 52), Size = new Size(190, 16), ForeColor = accent, Font = new Font("Segoe UI", 7F, FontStyle.Bold) });
            return card;
        }

        private Panel CreateDashboardPanel(string title, Point location, Size size)
        {
            var panel = new Panel
            {
                Location = location,
                Size = size,
                BackColor = Color.White
            };
            panel.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(226, 232, 240));
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };
            panel.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(16, 14),
                Size = new Size(260, 22),
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            });
            return panel;
        }

        private Control CreateDashboardLoanRow(Book book, int y, int width)
        {
            var row = new Panel { Location = new Point(14, y), Size = new Size(width - 28, 28), BackColor = Color.White };
            row.Controls.Add(new Label { Text = book.Title, Location = new Point(0, 2), Size = new Size(row.Width - 140, 14), ForeColor = Color.FromArgb(15, 23, 42), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
            row.Controls.Add(new Label { Text = book.BorrowedBy ?? "Cititor", Location = new Point(0, 15), Size = new Size(row.Width - 140, 12), ForeColor = Color.FromArgb(100, 116, 139), Font = new Font("Segoe UI", 6.8F) });
            row.Controls.Add(new Label { Text = book.DueDate?.ToString("dd MMM") ?? "-", Location = new Point(row.Width - 88, 7), Size = new Size(84, 14), TextAlign = ContentAlignment.MiddleRight, ForeColor = DueAdminColor(book), Font = new Font("Segoe UI", 7F, FontStyle.Bold) });
            row.Controls.Add(new Panel { Location = new Point(0, 27), Size = new Size(row.Width, 1), BackColor = Color.FromArgb(226, 232, 240) });
            return row;
        }

        private Control CreateDashboardTextRow(string title, string subtitle, int y, int width)
        {
            var row = new Panel { Location = new Point(14, y), Size = new Size(width - 28, 34), BackColor = Color.White };
            row.Controls.Add(new Label { Text = title, Location = new Point(0, 0), Size = new Size(row.Width, 18), ForeColor = Color.FromArgb(15, 23, 42), Font = new Font("Segoe UI", 8F, FontStyle.Bold) });
            row.Controls.Add(new Label { Text = subtitle, Location = new Point(0, 18), Size = new Size(row.Width, 14), ForeColor = Color.FromArgb(100, 116, 139), Font = new Font("Segoe UI", 7F) });
            return row;
        }

        private Control CreateActivityItem(string title, string subtitle, int y, int width)
        {
            var row = new Panel { Location = new Point(14, y), Size = new Size(width - 28, 34), BackColor = Color.White };
            var dot = new Panel { Location = new Point(0, 8), Size = new Size(18, 18), BackColor = Color.FromArgb(219, 234, 254) };
            row.Controls.Add(dot);
            row.Controls.Add(new Label { Text = title, Location = new Point(28, 1), Size = new Size(row.Width - 36, 16), ForeColor = Color.FromArgb(15, 23, 42), Font = new Font("Segoe UI", 7.2F, FontStyle.Bold) });
            row.Controls.Add(new Label { Text = subtitle, Location = new Point(28, 18), Size = new Size(row.Width - 36, 14), ForeColor = Color.FromArgb(100, 116, 139), Font = new Font("Segoe UI", 6.8F) });
            return row;
        }

        private Control CreateCatalogMiniCard(Book book)
        {
            var card = new Panel { Size = new Size(176, 70), BackColor = Color.FromArgb(248, 250, 252), Margin = new Padding(6) };
            card.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(226, 232, 240));
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            card.Controls.Add(new Panel { Location = new Point(10, 12), Size = new Size(30, 44), BackColor = Color.FromArgb(72, 105, 242) });
            card.Controls.Add(new Label { Text = book.Title, Location = new Point(50, 13), Size = new Size(116, 18), ForeColor = Color.FromArgb(15, 23, 42), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
            card.Controls.Add(new Label { Text = book.Author, Location = new Point(50, 32), Size = new Size(116, 14), ForeColor = Color.FromArgb(100, 116, 139), Font = new Font("Segoe UI", 6.8F) });
            card.Controls.Add(new Label { Text = book.IsBorrowed ? "Imprumutata" : "Disponibila", Location = new Point(50, 48), Size = new Size(116, 14), ForeColor = book.IsBorrowed ? Color.FromArgb(220, 38, 38) : Color.FromArgb(22, 163, 74), Font = new Font("Segoe UI", 6.8F, FontStyle.Bold) });
            return card;
        }

        private Button CreateSettingsButton(string text, int x, int y, int width)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 30),
                BackColor = Color.FromArgb(72, 105, 242),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private Models.User? ShowUserEditor(Models.User? existing)
        {
            using var dialog = new Form
            {
                Text = existing == null ? "Adauga utilizator" : "Editeaza utilizator",
                Size = new Size(420, 360),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            var lblName = new Label { Text = "Nume complet", Location = new Point(24, 24), AutoSize = true };
            var txtName = new TextBox { Text = existing?.FullName ?? "", Location = new Point(24, 48), Width = 350 };
            var lblEmail = new Label { Text = "Email", Location = new Point(24, 86), AutoSize = true };
            var txtEmail = new TextBox { Text = existing?.Email ?? "", Location = new Point(24, 110), Width = 350 };
            var lblUsername = new Label { Text = "Username", Location = new Point(24, 148), AutoSize = true };
            var txtUsername = new TextBox { Text = existing?.Username ?? "", Location = new Point(24, 172), Width = 350 };
            var lblRole = new Label { Text = "Rol", Location = new Point(24, 210), AutoSize = true };
            var cbRole = new ComboBox { Location = new Point(24, 234), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cbRole.Items.AddRange(new object[] { "User", "Admin", "Cititor" });
            cbRole.SelectedItem = string.IsNullOrWhiteSpace(existing?.Role) ? "User" : existing.Role;

            var btnOk = CreateSettingsButton("Salveaza", 198, 278, 90);
            var btnCancel = new Button { Text = "Anuleaza", Location = new Point(298, 278), Size = new Size(90, 30), DialogResult = DialogResult.Cancel };
            btnOk.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    MessageBox.Show("Completeaza numele si username-ul.", "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };

            dialog.Controls.AddRange(new Control[] { lblName, txtName, lblEmail, txtEmail, lblUsername, txtUsername, lblRole, cbRole, btnOk, btnCancel });
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return null;
            }

            return new Models.User
            {
                Id = existing?.Id ?? 0,
                FullName = txtName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Password = existing?.Password ?? "",
                Role = cbRole.SelectedItem?.ToString() ?? "User"
            };
        }

        private static Color DueAdminColor(Book book)
        {
            if (!book.DueDate.HasValue)
            {
                return Color.FromArgb(100, 116, 139);
            }

            return book.DueDate.Value.Date < DateTime.Today ? Color.FromArgb(220, 38, 38) : Color.FromArgb(22, 163, 74);
        }

        private void ShowCatalogPage()
        {
            panelContent.Controls.Clear();
            Panel catalogPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(45, 55, 95) };

            Label title = new Label { Text = "Catalog Cărți", ForeColor = Color.White, Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            catalogPanel.Controls.Add(title);
            FlowLayoutPanel catalogFlow = new FlowLayoutPanel { Location = new Point(20, 60), Size = new Size(catalogPanel.Width - 40, catalogPanel.Height - 80), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, AutoScroll = true };
            catalogPanel.Controls.Add(catalogFlow);

            // toolbar: create and search placeholder
            Button btnCreate = new Button { Text = "Adaugă carte", Location = new Point(catalogPanel.Width - 140, 18), Size = new Size(100, 28), Anchor = AnchorStyles.Top | AnchorStyles.Right, BackColor = Color.FromArgb(80, 120, 200), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.Click += (s, e) => {
                var newBook = new Book { Title = "Nouă carte", Author = "Autor" };
                using (var f = new BookDetailsForm(newBook))
                {
                    if (f.ShowDialog() == DialogResult.OK)
                    {
                        _catalogService.Add(newBook);
                        ShowCatalogPage();
                        ShowDashboardPage();
                    }
                }
            };
            catalogPanel.Controls.Add(btnCreate);

            // render real books (apply header search filter if present)
            var books = _catalogService.GetAll();
            if (!string.IsNullOrWhiteSpace(_searchQuery))
            {
                var q = _searchQuery.ToLower();
                books = books.Where(b => (b.Title ?? "").ToLower().Contains(q) || (b.Author ?? "").ToLower().Contains(q)).ToList();
            }
            foreach (var book in books)
            {
                Panel card = new Panel { Size = new Size(220, 120), BackColor = Color.FromArgb(245, 246, 250), Margin = new Padding(8) };
                card.Controls.Add(CreateCatalogCover(book, new Point(10, 16), new Size(60, 80)));
                Label t = new Label { Text = book.Title, Location = new Point(80, 10), Font = new Font("Segoe UI", 9F, FontStyle.Bold), AutoSize = false, Size = new Size(120, 22) };
                Label a = new Label { Text = book.Author, Location = new Point(80, 36), Font = new Font("Segoe UI", 8F), ForeColor = Color.FromArgb(100, 100, 100), AutoSize = true };

                Button btnDetails = new Button { Text = "Detalii", Size = new Size(60, 26), Location = new Point(80, 76), BackColor = Color.FromArgb(100, 110, 150), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnDetails.FlatAppearance.BorderSize = 0;
                btnDetails.Click += (s, e) => {
                    using (var f = new BookDetailsForm(book))
                    {
                        if (f.ShowDialog() == DialogResult.OK)
                        {
                            _catalogService.Update(book);
                            ShowCatalogPage();
                            ShowDashboardPage();
                        }
                    }
                };

                Button btnDelete = new Button { Text = "Șterge", Size = new Size(60, 26), Location = new Point(148, 76), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                btnDelete.FlatAppearance.BorderSize = 0;
                btnDelete.Click += (s, e) => {
                    var ok = MessageBox.Show($"Ștergeți cartea '{book.Title}'?", "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (ok == DialogResult.Yes)
                    {
                        _catalogService.Delete(book.Id);
                        ShowCatalogPage();
                        ShowDashboardPage();
                    }
                };

                card.Controls.Add(t); card.Controls.Add(a); card.Controls.Add(btnDetails); card.Controls.Add(btnDelete);
                catalogFlow.Controls.Add(card);
            }

            panelContent.Controls.Add(catalogPanel);
        }

        private Control CreateCatalogCover(Book book, Point location, Size size)
        {
            if (!string.IsNullOrWhiteSpace(book.CoverImagePath) && File.Exists(book.CoverImagePath))
            {
                try
                {
                    var cover = new PictureBox
                    {
                        Location = location,
                        Size = size,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        BackColor = Color.FromArgb(230, 235, 245),
                        BorderStyle = BorderStyle.FixedSingle
                    };
                    using var image = Image.FromFile(book.CoverImagePath);
                    cover.Image = new Bitmap(image);
                    return cover;
                }
                catch
                {
                }
            }

            var thumb = new Panel { Size = size, Location = location, BackColor = Color.FromArgb(220, 220, 220) };
            thumb.Controls.Add(new Label
            {
                Text = "COPERTA",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 7F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139)
            });
            return thumb;
        }

        private void ShowSettingsPage()
        {
            if (DateTime.MinValue < DateTime.MaxValue)
            {
                RenderModernSettingsPage();
                return;
            }

            // În ShowSettingsPage:
            FlowLayoutPanel mainContainer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true, // Adaugă scrollbar dacă setările sunt multe
                WrapContents = false,
                FlowDirection = FlowDirection.TopDown, // Aliniere verticală
                Padding = new Padding(20)
            };
            panelContent.Controls.Clear();
            var settings = _settingsService.Get();

            // 1. Containerul care permite scroll
            Panel scrollContainer = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20)
            };

            // 2. Grila cu 2 coloane
            TableLayoutPanel mainGrid = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 3, // Se va extinde automat
                Dock = DockStyle.Top, // Important: Top pentru a lăsa AutoScroll-ul să meargă în jos
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };

            // Setăm coloanele să fie egale (50% - 50%)
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            scrollContainer.Controls.Add(mainGrid);
            panelContent.Controls.Add(scrollContainer);
            // Use SplitContainer so left and right fill the full page without large gaps
            SplitContainer split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = (int)(this.ClientSize.Width * 0.62), IsSplitterFixed = false };
            split.Panel1.Padding = new Padding(0);
            split.Panel2.Padding = new Padding(0);

            FlowLayoutPanel leftFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(0), Margin = new Padding(0) };
            FlowLayoutPanel rightFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(0), Margin = new Padding(0) };

            // Loan settings - full width card
            Panel loanBox = CreateCardPanel("📘 Setări Împrumuturi");
            loanBox.Width = Math.Max(400, split.Panel1.ClientSize.Width - 20);
            loanBox.Padding = new Padding(18);
            loanBox.Margin = new Padding(0, 0, 0, 12);

            Label lblDur = new Label { Text = "Durată standard împrumut", ForeColor = Color.White, Font = new Font("Segoe UI", 9F), AutoSize = true, Location = new Point(18, 18) };
            ComboBox cbDur = new ComboBox { Location = new Point(260, 14), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            cbDur.Items.AddRange(new object[] { "7 zile", "14 zile", "21 zile", "28 zile" });
            cbDur.SelectedItem = settings.LoanDurationDays + " zile";

            Label lblMax = new Label { Text = "Maxim cărți per utilizator", ForeColor = Color.White, Font = new Font("Segoe UI", 9F), AutoSize = true, Location = new Point(18, 52) };
            NumericUpDown numMax = new NumericUpDown { Location = new Point(260, 48), Width = 100, Minimum = 1, Maximum = 20, Value = settings.MaxBooksPerUser, Anchor = AnchorStyles.Top | AnchorStyles.Right };

            Label lblPen = new Label { Text = "Penalizare / zi (RON)", ForeColor = Color.White, Font = new Font("Segoe UI", 9F), AutoSize = true, Location = new Point(18, 86) };
            NumericUpDown numPen = new NumericUpDown { Location = new Point(260, 82), Width = 100, DecimalPlaces = 2, Minimum = 0, Maximum = 1000, Value = settings.PenaltyPerDay, Anchor = AnchorStyles.Top | AnchorStyles.Right };

            loanBox.Controls.AddRange(new Control[] { lblDur, cbDur, lblMax, numMax, lblPen, numPen });
            leftFlow.Controls.Add(loanBox);

            // Library info card - larger
            Panel infoBox = CreateCardPanel("🏛 Informații Bibliotecă");
            infoBox.Width = Math.Max(400, split.Panel1.ClientSize.Width - 20);
            infoBox.Padding = new Padding(18);
            infoBox.Margin = new Padding(0, 0, 0, 12);

            Label ln = new Label { Text = "Nume bibliotecă", ForeColor = Color.White, Location = new Point(18, 12), AutoSize = true };
            TextBox tbName = new TextBox { Text = settings.LibraryName, Location = new Point(18, 36), Width = infoBox.Width - 36, Anchor = AnchorStyles.Left | AnchorStyles.Right };
            Label la = new Label { Text = "Adresă", ForeColor = Color.White, Location = new Point(18, 72), AutoSize = true };
            TextBox tbAddr = new TextBox { Text = settings.Address, Location = new Point(18, 96), Width = infoBox.Width - 36, Anchor = AnchorStyles.Left | AnchorStyles.Right };
            Label lp = new Label { Text = "Telefon", ForeColor = Color.White, Location = new Point(18, 132), AutoSize = true };
            TextBox tbPhone = new TextBox { Text = settings.Phone, Location = new Point(18, 156), Width = (infoBox.Width - 54) / 2, Anchor = AnchorStyles.Left | AnchorStyles.Right };
            Label le = new Label { Text = "Email", ForeColor = Color.White, Location = new Point(28 + tbPhone.Width, 132), AutoSize = true };
            TextBox tbEmail = new TextBox { Text = settings.Email, Location = new Point(28 + tbPhone.Width, 156), Width = (infoBox.Width - 54) / 2, Anchor = AnchorStyles.Left | AnchorStyles.Right };

            infoBox.Controls.AddRange(new Control[] { ln, tbName, la, tbAddr, lp, tbPhone, le, tbEmail });
            leftFlow.Controls.Add(infoBox);

            // Security card
            Panel secBox = CreateCardPanel("🔒 Securitate");
            secBox.Width = Math.Max(400, split.Panel1.ClientSize.Width - 20);
            secBox.Padding = new Padding(18);
            secBox.Margin = new Padding(0, 0, 0, 12);
            Label lOld = new Label { Text = "Parolă veche", ForeColor = Color.White, Location = new Point(18, 12), AutoSize = true };
            TextBox tbOld = new TextBox { Location = new Point(18, 36), Width = secBox.Width - 36, UseSystemPasswordChar = true, Anchor = AnchorStyles.Left | AnchorStyles.Right };
            Label lNew = new Label { Text = "Parolă nouă", ForeColor = Color.White, Location = new Point(18, 72), AutoSize = true };
            TextBox tbNew = new TextBox { Location = new Point(18, 96), Width = secBox.Width - 36, UseSystemPasswordChar = true, Anchor = AnchorStyles.Left | AnchorStyles.Right };
            Button btnChangePass = new Button { Text = "Schimbă parola", Location = new Point(secBox.Width - 160, 96), Size = new Size(140, 30), BackColor = Color.FromArgb(80, 120, 200), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnChangePass.FlatAppearance.BorderSize = 0;
            btnChangePass.Click += (s, e) =>
            {
                if (tbOld.Text != settings.AdminPassword) MessageBox.Show("Parola veche este incorectă.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else if (string.IsNullOrWhiteSpace(tbNew.Text)) MessageBox.Show("Parola nouă nu poate fi goală.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else { settings.AdminPassword = tbNew.Text; _settingsService.Save(settings); MessageBox.Show("Parola a fost schimbată.", "Ok", MessageBoxButtons.OK, MessageBoxIcon.Information); tbOld.Text = tbNew.Text = ""; }
            };
            secBox.Controls.AddRange(new Control[] { lOld, tbOld, lNew, tbNew, btnChangePass });
            leftFlow.Controls.Add(secBox);

            // RIGHT column content
            Panel notifBox = CreateCardPanel("🔔 Notificări");
            notifBox.Width = Math.Max(300, split.Panel2.ClientSize.Width - 20);
            notifBox.Padding = new Padding(18);
            notifBox.Margin = new Padding(0, 0, 0, 12);
            CheckBox cbOver = new CheckBox { Text = "Notifică la întârziere", ForeColor = Color.White, Location = new Point(18, 18), Checked = settings.NotifyOnOverdue, AutoSize = true };
            CheckBox cbEmail = new CheckBox { Text = "Trimite email utilizatorilor", ForeColor = Color.White, Location = new Point(18, 46), Checked = settings.SendEmailNotifications, AutoSize = true };
            notifBox.Controls.AddRange(new Control[] { cbOver, cbEmail });

            Panel backupBox = CreateCardPanel("Backup & Export");
            backupBox.Width = Math.Max(300, split.Panel2.ClientSize.Width - 20);
            backupBox.Padding = new Padding(18);
            backupBox.Margin = new Padding(0, 0, 0, 12);
            Button btnExportSql = new Button { Text = "Exportă catalog (JSON)", Location = new Point(18, 18), Size = new Size(200, 36), BackColor = Color.FromArgb(60, 90, 170), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnExportSql.FlatAppearance.BorderSize = 0;
            btnExportSql.Click += (s, e) => {
                using (SaveFileDialog sfd = new SaveFileDialog { Filter = "JSON catalog|catalog.json|CSV|catalog.csv", FileName = "catalog.json" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        try { File.Copy(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "catalog.json"), sfd.FileName, true); MessageBox.Show("Export realizat.", "Ok", MessageBoxButtons.OK, MessageBoxIcon.Information); settings.LastBackup = DateTime.Now; _settingsService.Save(settings); }
                        catch { MessageBox.Show("Eroare la export.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    }
                }
            };
            Button btnExportCsv = new Button { Text = "Exportă în CSV", Location = new Point(230, 18), Size = new Size(140, 36), BackColor = Color.FromArgb(60, 90, 170), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnExportCsv.FlatAppearance.BorderSize = 0;
            btnExportCsv.Click += (s, e) => {
                using (SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV|catalog.csv", FileName = "catalog.csv" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        try {
                            var books = _catalogService.GetAll();
                            using (var sw = new StreamWriter(sfd.FileName))
                            {
                                sw.WriteLine("Id,Title,Author,IsBorrowed,BorrowedBy,DueDate,Rating");
                                foreach (var b in books) sw.WriteLine($"\"{b.Id}\",\"{b.Title}\",\"{b.Author}\",{b.IsBorrowed},\"{b.BorrowedBy}\",\"{b.DueDate}\",{b.Rating}");
                            }
                            MessageBox.Show("CSV salvat.", "Ok", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            settings.LastBackup = DateTime.Now; _settingsService.Save(settings);
                        } catch { MessageBox.Show("Eroare la export CSV.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    }
                }
            };
            backupBox.Controls.AddRange(new Control[] { btnExportSql, btnExportCsv });

            Panel otherBox = CreateCardPanel("Alte Setări");
            otherBox.Width = Math.Max(300, split.Panel2.ClientSize.Width - 20);
            otherBox.Padding = new Padding(18);
            otherBox.Margin = new Padding(0, 0, 0, 12);
            CheckBox cbRec = new CheckBox { Text = "Recomandări cărți", ForeColor = Color.White, Location = new Point(18, 18), Checked = settings.EnableRecommendations, AutoSize = true };
            CheckBox cbHist = new CheckBox { Text = "Istoric împrumuturi", ForeColor = Color.White, Location = new Point(18, 46), Checked = settings.KeepBorrowHistory, AutoSize = true };
            CheckBox cbRate = new CheckBox { Text = "Rating cărți", ForeColor = Color.White, Location = new Point(18, 74), Checked = settings.EnableRatings, AutoSize = true };

            Label lblTheme = new Label { Text = "Temă UI", ForeColor = Color.White, Location = new Point(18, 110), AutoSize = true };
            ComboBox cbTheme = new ComboBox { Location = new Point(90, 106), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cbTheme.Items.AddRange(new object[] { "Dark", "Light" });
            cbTheme.SelectedItem = string.IsNullOrWhiteSpace(settings.Theme) ? "Dark" : settings.Theme;
            cbTheme.SelectedIndexChanged += (s, e) => { settings.Theme = cbTheme.SelectedItem.ToString(); _settingsService.Save(settings); ApplyTheme(settings.Theme); };

            Label lblLang = new Label { Text = "Limba", ForeColor = Color.White, Location = new Point(18, 146), AutoSize = true };
            ComboBox cbLang = new ComboBox { Location = new Point(90, 142), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cbLang.Items.AddRange(new object[] { "Română", "English" });
            cbLang.SelectedItem = settings.Language == "en" ? "English" : "Română";
            cbLang.SelectedIndexChanged += (s, e) => { settings.Language = (cbLang.SelectedItem.ToString() == "English") ? "en" : "ro"; _settingsService.Save(settings); MessageBox.Show("Limba a fost salvată. Repornire recomandată pentru aplicare completă.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); };

            otherBox.Controls.AddRange(new Control[] { cbRec, cbHist, cbRate, lblTheme, cbTheme, lblLang, cbLang });
            rightFlow.Controls.AddRange(new Control[] { notifBox, backupBox, otherBox });

            // Save button
            Button btnSave = new Button { Text = "Salvează setările", Size = new Size(240, 40), BackColor = Color.FromArgb(60, 160, 210), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                settings.LibraryName = tbName.Text;
                settings.Address = tbAddr.Text;
                settings.Phone = tbPhone.Text;
                settings.Email = tbEmail.Text;
                settings.MaxBooksPerUser = (int)numMax.Value;
                settings.PenaltyPerDay = numPen.Value;
                settings.NotifyOnOverdue = cbOver.Checked;
                settings.SendEmailNotifications = cbEmail.Checked;
                settings.EnableRecommendations = cbRec.Checked;
                settings.KeepBorrowHistory = cbHist.Checked;
                settings.EnableRatings = cbRate.Checked;
                int.TryParse((cbDur.SelectedItem ?? "14 zile").ToString().Split(' ')[0], out int dval);
                settings.LoanDurationDays = dval > 0 ? dval : 14;
                _settingsService.Save(settings);
                ApplyTheme(settings.Theme);
                MessageBox.Show("Setările au fost salvate.", "Ok", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            // assemble
            split.Panel1.Controls.Add(leftFlow);
            split.Panel2.Controls.Add(rightFlow);
            // place save button at bottom right of right panel
            split.Panel2.Controls.Add(btnSave);
            btnSave.Location = new Point(split.Panel2.ClientSize.Width - btnSave.Width - 20, Math.Max(split.Panel2.ClientSize.Height - 60, 20));

            scrollContainer.Controls.Add(split);
        }

        private void RenderModernSettingsPage()
        {
            panelContent.Controls.Clear();
            panelContent.BackColor = Color.FromArgb(244, 247, 252);
            panelContent.AutoScroll = true;
            var settings = _settingsService.Get();

            var title = new Label
            {
                Text = "Setari",
                Location = new Point(18, 18),
                Size = new Size(220, 28),
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold)
            };
            panelContent.Controls.Add(title);

            var btnSaveTop = CreateSettingsButton("Salveaza", panelContent.ClientSize.Width - 142, 18, 104);
            btnSaveTop.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelContent.Controls.Add(btnSaveTop);

            int leftX = 18;
            int topY = 72;
            int gap = 14;
            int rightWidth = Math.Min(330, Math.Max(285, panelContent.ClientSize.Width / 3));
            int rightX = Math.Max(leftX + 540 + gap, panelContent.ClientSize.Width - rightWidth - 18);
            int leftWidth = Math.Max(520, rightX - leftX - gap);

            var loanBox = CreateSettingsSection("Parametri imprumuturi", leftX, topY, leftWidth, 190);
            var cbDur = new ComboBox { Location = new Point(330, 62), Width = leftWidth - 370, DropDownStyle = ComboBoxStyle.DropDownList };
            cbDur.Items.AddRange(new object[] { "7 zile", "14 zile", "21 zile", "28 zile" });
            cbDur.SelectedItem = settings.LoanDurationDays + " zile";
            var numMax = new NumericUpDown { Location = new Point(330, 104), Width = leftWidth - 370, Minimum = 1, Maximum = 20, Value = settings.MaxBooksPerUser };
            var numPen = new NumericUpDown { Location = new Point(330, 146), Width = leftWidth - 370, DecimalPlaces = 2, Minimum = 0, Maximum = 1000, Value = settings.PenaltyPerDay };
            AddSettingsField(loanBox, "Durata standard imprumut", 62);
            AddSettingsField(loanBox, "Maxim carti per utilizator", 104);
            AddSettingsField(loanBox, "Penalizare / zi (RON)", 146);
            loanBox.Controls.AddRange(new Control[] { cbDur, numMax, numPen });
            panelContent.Controls.Add(loanBox);

            var infoBox = CreateSettingsSection("Informatii biblioteca", leftX, topY + 190 + gap, leftWidth, 240);
            AddSettingsField(infoBox, "Nume biblioteca", 58);
            var tbName = new TextBox { Text = settings.LibraryName, Location = new Point(20, 82), Width = leftWidth - 40 };
            AddSettingsField(infoBox, "Adresa", 118);
            var tbAddr = new TextBox { Text = settings.Address, Location = new Point(20, 142), Width = leftWidth - 40 };
            AddSettingsField(infoBox, "Telefon", 178);
            var tbPhone = new TextBox { Text = settings.Phone, Location = new Point(20, 202), Width = (leftWidth - 54) / 2 };
            AddSettingsField(infoBox, "Email", 178, 32 + tbPhone.Width);
            var tbEmail = new TextBox { Text = settings.Email, Location = new Point(32 + tbPhone.Width, 202), Width = (leftWidth - 54) / 2 };
            infoBox.Controls.AddRange(new Control[] { tbName, tbAddr, tbPhone, tbEmail });
            panelContent.Controls.Add(infoBox);

            var passBox = CreateSettingsSection("Setari parola", leftX, topY + 190 + gap + 240 + gap, leftWidth, 220);
            AddSettingsField(passBox, "Parola veche", 58);
            int passInputWidth = Math.Min(320, Math.Max(220, leftWidth - 275));
            var tbOld = new TextBox { Location = new Point(235, 56), Width = passInputWidth, UseSystemPasswordChar = true };
            AddSettingsField(passBox, "Parola noua", 98);
            var tbNew = new TextBox { Location = new Point(235, 96), Width = passInputWidth, UseSystemPasswordChar = true };
            AddSettingsField(passBox, "Confirma parola noua", 138);
            var tbConfirm = new TextBox { Location = new Point(235, 136), Width = passInputWidth, UseSystemPasswordChar = true };
            var btnChangePass = CreateSettingsButton("Schimba parola", 235, 176, 150);
            passBox.Controls.AddRange(new Control[] { tbOld, tbNew, tbConfirm, btnChangePass });
            panelContent.Controls.Add(passBox);

            var notifBox = CreateSettingsSection("Notificari", rightX, topY, rightWidth, 130);
            var cbOver = new CheckBox { Text = "Notifica la intarzieri", Location = new Point(20, 54), Checked = settings.NotifyOnOverdue, AutoSize = true, ForeColor = Color.FromArgb(31, 41, 55) };
            var cbEmail = new CheckBox { Text = "Trimite email utilizatorilor", Location = new Point(20, 86), Checked = settings.SendEmailNotifications, AutoSize = true, ForeColor = Color.FromArgb(31, 41, 55) };
            notifBox.Controls.AddRange(new Control[] { cbOver, cbEmail });
            panelContent.Controls.Add(notifBox);

            var backupBox = CreateSettingsSection("Backup & Export", rightX, topY + 130 + gap, rightWidth, 105);
            var btnExport = CreateSettingsButton("Exporta catalog (JSON)", 20, 56, rightWidth - 40);
            btnExport.Click += (s, e) => ExportCatalogJson(settings);
            backupBox.Controls.Add(btnExport);
            panelContent.Controls.Add(backupBox);

            var otherBox = CreateSettingsSection("Alte setari", rightX, topY + 130 + gap + 105 + gap, rightWidth, 255);
            var cbRec = new CheckBox { Text = "Recomandari carti", Location = new Point(20, 52), Checked = settings.EnableRecommendations, AutoSize = true, ForeColor = Color.FromArgb(31, 41, 55) };
            var cbHist = new CheckBox { Text = "Istoric imprumuturi", Location = new Point(20, 84), Checked = settings.KeepBorrowHistory, AutoSize = true, ForeColor = Color.FromArgb(31, 41, 55) };
            var cbRate = new CheckBox { Text = "Rating carti", Location = new Point(20, 116), Checked = settings.EnableRatings, AutoSize = true, ForeColor = Color.FromArgb(31, 41, 55) };
            AddSettingsField(otherBox, "Tema UI", 152);
            var cbTheme = new ComboBox { Location = new Point(20, 176), Width = rightWidth - 40, DropDownStyle = ComboBoxStyle.DropDownList };
            cbTheme.Items.AddRange(new object[] { "Light", "Dark" });
            cbTheme.SelectedItem = string.IsNullOrWhiteSpace(settings.Theme) ? "Light" : settings.Theme;
            AddSettingsField(otherBox, "Limba", 208);
            var cbLang = new ComboBox { Location = new Point(20, 232), Width = rightWidth - 40, DropDownStyle = ComboBoxStyle.DropDownList };
            cbLang.Items.AddRange(new object[] { "Romana", "English" });
            cbLang.SelectedItem = settings.Language == "en" ? "English" : "Romana";
            otherBox.Controls.AddRange(new Control[] { cbRec, cbHist, cbRate, cbTheme, cbLang });
            panelContent.Controls.Add(otherBox);

            void SaveSettings()
            {
                settings.LibraryName = tbName.Text;
                settings.Address = tbAddr.Text;
                settings.Phone = tbPhone.Text;
                settings.Email = tbEmail.Text;
                settings.MaxBooksPerUser = (int)numMax.Value;
                settings.PenaltyPerDay = numPen.Value;
                settings.NotifyOnOverdue = cbOver.Checked;
                settings.SendEmailNotifications = cbEmail.Checked;
                settings.EnableRecommendations = cbRec.Checked;
                settings.KeepBorrowHistory = cbHist.Checked;
                settings.EnableRatings = cbRate.Checked;
                settings.Theme = cbTheme.SelectedItem?.ToString() ?? "Light";
                settings.Language = cbLang.SelectedItem?.ToString() == "English" ? "en" : "ro";
                int.TryParse((cbDur.SelectedItem ?? "14 zile").ToString()!.Split(' ')[0], out int days);
                settings.LoanDurationDays = days > 0 ? days : 14;
                _settingsService.Save(settings);
                ApplyTheme(settings.Theme);
                MessageBox.Show("Setarile au fost salvate.", "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            btnSaveTop.Click += (s, e) => SaveSettings();
            cbTheme.SelectedIndexChanged += (s, e) =>
            {
                settings.Theme = cbTheme.SelectedItem?.ToString() ?? "Light";
                _settingsService.Save(settings);
                ApplyTheme(settings.Theme);
                RenderModernSettingsPage();
            };
            cbLang.SelectedIndexChanged += (s, e) =>
            {
                settings.Language = cbLang.SelectedItem?.ToString() == "English" ? "en" : "ro";
                _settingsService.Save(settings);
            };
            btnChangePass.Click += (s, e) =>
            {
                if (tbOld.Text != settings.AdminPassword)
                {
                    MessageBox.Show("Parola veche este incorecta.", "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (string.IsNullOrWhiteSpace(tbNew.Text) || tbNew.Text != tbConfirm.Text)
                {
                    MessageBox.Show("Parola noua trebuie completata si confirmata corect.", "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                settings.AdminPassword = tbNew.Text;
                _settingsService.Save(settings);
                tbOld.Text = tbNew.Text = tbConfirm.Text = "";
                MessageBox.Show("Parola a fost schimbata.", "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
        }

        private Panel CreateSettingsSection(string title, int x, int y, int width, int height)
        {
            var panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            panel.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(226, 232, 240));
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };
            panel.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(20, 18),
                Size = new Size(width - 40, 22),
                ForeColor = Color.FromArgb(31, 41, 55),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            });
            panel.Controls.Add(new Panel { Location = new Point(0, 48), Size = new Size(width, 1), BackColor = Color.FromArgb(226, 232, 240) });
            return panel;
        }

        private void AddSettingsField(Control parent, string text, int y, int x = 20)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(230, 20),
                ForeColor = Color.FromArgb(31, 41, 55),
                Font = new Font("Segoe UI", 8F)
            });
        }

        private void ExportCatalogJson(Settings settings)
        {
            using var sfd = new SaveFileDialog { Filter = "JSON catalog|catalog.json", FileName = "catalog.json" };
            if (sfd.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                File.Copy(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "catalog.json"), sfd.FileName, true);
                settings.LastBackup = DateTime.Now;
                _settingsService.Save(settings);
                MessageBox.Show("Export realizat.", "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Eroare la export.", "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Logout()
        {
            var login = new LoginForm();
            login.Show();
            Close();
        }

        private Panel CreateCardPanel(string title)
        {
            Panel p = new Panel
            {
                BackColor = Color.FromArgb(32, 42, 68), // Fundal închis conform imaginii
                Padding = new Padding(20, 45, 20, 20),
                Margin = new Padding(10),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(450, 0) 
            };

            p.Paint += (s, e) => {
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Desenăm bordura exterioară (opțional, pentru contrast)
                using (Pen pen = new Pen(Color.FromArgb(45, 55, 85), 1))
                {
                    // Desenăm un dreptunghi cu colțuri ușor rotunjite
                    g.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                }
            };

            // Titlul secțiunii cu iconiță (simulat prin text sau font special)
            Label lbl = new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(45, 15),
                AutoSize = true
            };

            p.Controls.Add(lbl);
            return p;
        }
        private Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                ForeColor = Color.White,
                Location = new Point(x, y),
                AutoSize = true
            };
        }

        private TextBox CreateTextBox(string value, int x, int y)
        {
            return new TextBox
            {
                Text = value,
                Location = new Point(x, y),
                Width = 430
            };
        }

        private TextBox CreatePasswordBox(int x, int y)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Width = 280,
                UseSystemPasswordChar = true
            };
        }

        private static string LocalIpAddress()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                var address = host.AddressList.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip));
                return address?.ToString() ?? "127.0.0.1";
            }
            catch
            {
                return "127.0.0.1";
            }
        }

        private Button CreateBlueButton(string text, int x, int y)
        {
            Button b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(140, 32),
                BackColor = Color.FromArgb(80, 120, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            b.FlatAppearance.BorderSize = 0;

            return b;
        }

        private CheckBox CreateCheckBox(string text, int x, int y)
        {
            return new CheckBox
            {
                Text = text,
                ForeColor = Color.White,
                Location = new Point(x, y),
                AutoSize = true
            };
        }

        private void AddMenuLabel(string text, int y)
        {
            panelSidebar.Controls.Add(new Label
            {
                Text = text,
                ForeColor = Color.FromArgb(120, 130, 180),
                Font = new Font("Segoe UI", 7, FontStyle.Bold),
                Location = new Point(20, y),
                AutoSize = true
            });
        }

        private void AddStatCard(string title, string val, string sub, Color accent)
        {
            bool light = string.Equals(_settingsService?.Get().Theme, "Light", StringComparison.OrdinalIgnoreCase);
            Panel p = new Panel { Size = new Size(222, 104), BackColor = light ? Color.White : Color.FromArgb(30, 41, 59), Margin = new Padding(0, 0, 18, 0) };
            p.Controls.Add(new Label { Text = title, Location = new Point(16, 14), ForeColor = light ? Color.FromArgb(107, 114, 128) : Color.FromArgb(148, 163, 184), AutoSize = true });
            p.Controls.Add(new Label { Text = val, Location = new Point(16, 38), Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = light ? Color.FromArgb(31, 41, 55) : Color.White, AutoSize = true });
            p.Controls.Add(new Label { Text = sub, Location = new Point(16, 78), ForeColor = accent, Font = new Font("Segoe UI", 8), AutoSize = true });
            flowStats.Controls.Add(p);
        }

        // Event handlers for designer-added header buttons
        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            this.WindowState = (this.WindowState == FormWindowState.Maximized) ? FormWindowState.Normal : FormWindowState.Maximized;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pbAvatar_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp;*.gif";
                ofd.Title = "Selectează avatar";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                        {
                            var img = Image.FromStream(fs);
                            // assign a copy so original file isn't locked
                            pbAvatar.Image = new Bitmap(img);
                        }
                        var settings = _settingsService.Get();
                        settings.AdminAvatarPath = ofd.FileName;
                        _settingsService.Save(settings);
                        LoadAdminAvatar();
                    }
                    catch
                    {
                        MessageBox.Show("Nu se poate încărca imaginea.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
