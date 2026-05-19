using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using Library.Data;
using Library.Models;
using Library.Services;
using MySql.Data.MySqlClient;

namespace Library.Forms
{
    public class UserForm : Form
    {
        private readonly ICatalogService _catalogService;
        private readonly IUserService _userService;
        private readonly SettingsService _settingsService;
        private readonly User _currentUser;

        private Panel panelSidebar = null!;
        private Panel panelHeader = null!;
        private Panel panelContent = null!;
        private Panel panelFooter = null!;
        private Label lblPageTitle = null!;
        private Label lblUserName = null!;
        private Button btnHome = null!;
        private Button btnCatalog = null!;
        private Button btnMyLoans = null!;
        private Button btnProfile = null!;
        private Button btnSidebarLogout = null!;
        private PictureBox pbSidebarAvatar = null!;
        private Label lblSidebarName = null!;
        private Label lblSidebarRole = null!;
        private string _activePage = "home";
        private bool _isDarkMode;

        private static readonly Color AppBackground = Color.FromArgb(244, 247, 252);
        private static readonly Color SidebarBackground = Color.FromArgb(18, 24, 42);
        private static readonly Color SidebarActive = Color.FromArgb(72, 105, 242);
        private static readonly Color Primary = Color.FromArgb(72, 105, 242);
        private static readonly Color PrimaryDark = Color.FromArgb(48, 76, 205);
        private static readonly Color TextStrong = Color.FromArgb(31, 41, 55);
        private static readonly Color TextMuted = Color.FromArgb(107, 114, 128);
        private static readonly Color BorderSoft = Color.FromArgb(226, 232, 240);
        private static readonly Font FontTitle = new Font("Segoe UI", 18F, FontStyle.Bold);
        private static readonly Font FontSection = new Font("Segoe UI", 11F, FontStyle.Bold);
        private static readonly Font FontBody = new Font("Segoe UI", 9F, FontStyle.Regular);
        private static readonly Font FontSmall = new Font("Segoe UI", 8F, FontStyle.Regular);

        public UserForm(User user)
        {
            _currentUser = user;
            _catalogService = new CatalogService();
            _userService = new UserService();
            _settingsService = new SettingsService();
            _isDarkMode = string.Equals(_settingsService.Get().Theme, "Dark", StringComparison.OrdinalIgnoreCase);

            InitializeLayout();
            RenderHome();
        }

        private void InitializeLayout()
        {
            Text = "LibraryDesk - User";
            MinimumSize = new Size(980, 640);
            Size = new Size(1180, 720);
            StartPosition = FormStartPosition.CenterScreen;
            Font = FontBody;
            BackColor = PageBackColor();

            panelSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = SidebarBackColor(),
                Padding = new Padding(16, 18, 16, 16)
            };

            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 74,
                BackColor = HeaderBackColor(),
                Padding = new Padding(28, 14, 24, 10)
            };

            panelContent = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = PageBackColor(),
                Padding = new Padding(28, 22, 28, 28)
            };

            panelFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 48,
                BackColor = HeaderBackColor(),
                Padding = new Padding(24, 0, 24, 0)
            };

            BuildSidebar();
            BuildHeader();
            BuildFooter("User");

            Controls.Add(panelContent);
            Controls.Add(panelFooter);
            Controls.Add(panelHeader);
            Controls.Add(panelSidebar);
        }

        private void BuildSidebar()
        {
            var brandLogo = new PictureBox
            {
                Location = new Point(18, 16),
                Size = new Size(198, 78),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Image = CreateBrandLogo(198, 78)
            };

            var principal = new Label
            {
                Text = "PRINCIPAL",
                Location = new Point(18, 116),
                Size = new Size(180, 20),
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold)
            };

            btnHome = CreateNavButton("Dashboard", 146);
            btnHome.Click += (s, e) => RenderHome();
            btnCatalog = CreateNavButton("Carti", 198);
            btnCatalog.Click += (s, e) => RenderCatalog();
            btnMyLoans = CreateNavButton("Imprumuturi", 250);
            btnMyLoans.Click += (s, e) => RenderMyLoans();
            btnProfile = CreateNavButton("Profil", 302);
            btnProfile.Click += (s, e) => RenderProfile();
            btnSidebarLogout = CreateNavButton("Logout", 354);
            btnSidebarLogout.Click += (s, e) => Logout();

            var accountCard = new RoundedPanel
            {
                Dock = DockStyle.Bottom,
                Height = 86,
                BackColor = Color.FromArgb(25, 34, 57),
                Radius = 12,
                Padding = new Padding(12)
            };
            pbSidebarAvatar = new PictureBox
            {
                Location = new Point(12, 16),
                Size = new Size(38, 38),
                BackColor = Primary,
                Cursor = Cursors.Hand,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            pbSidebarAvatar.Click += (s, e) => ChangeAvatar();
            LoadAvatarInto(pbSidebarAvatar, 38);
            accountCard.Controls.Add(pbSidebarAvatar);

            lblSidebarName = new Label
            {
                Text = _currentUser.FullName,
                Location = new Point(60, 14),
                Size = new Size(126, 20),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            accountCard.Controls.Add(lblSidebarName);

            lblSidebarRole = new Label
            {
                Text = string.IsNullOrWhiteSpace(_currentUser.Role) ? "Cititor" : _currentUser.Role,
                Location = new Point(60, 36),
                Size = new Size(126, 18),
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = FontSmall
            };
            accountCard.Controls.Add(lblSidebarRole);

            panelSidebar.Controls.Add(accountCard);
            panelSidebar.Controls.AddRange(new Control[] { btnSidebarLogout, btnProfile, btnMyLoans, btnCatalog, btnHome, principal, brandLogo });
        }

        private void BuildHeader()
        {
            lblPageTitle = new Label
            {
                Text = "Acasa",
                AutoSize = true,
                Location = new Point(28, 16),
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = TextStrong
            };
            lblUserName = new Label
            {
                Text = $"Salut, {_currentUser.FullName}",
                AutoSize = true,
                Location = new Point(28, 42),
                Font = FontSmall,
                ForeColor = TextMuted
            };

            var btnRefresh = CreateHeaderButton("Actualizeaza", 132);
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(panelHeader.Width - 290, 21);
            btnRefresh.Click += (s, e) => RefreshActivePage();

            var btnLogout = CreateHeaderButton("Inchide", 92);
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Location = new Point(panelHeader.Width - 144, 21);
            btnLogout.Click += (s, e) => Close();

            panelHeader.Resize += (s, e) =>
            {
                btnRefresh.Location = new Point(panelHeader.Width - 290, 21);
                btnLogout.Location = new Point(panelHeader.Width - 144, 21);
            };

            panelHeader.Controls.AddRange(new Control[] { lblPageTitle, lblUserName, btnRefresh, btnLogout });
        }

        private void BuildFooter(string role)
        {
            panelFooter.Controls.Clear();
            var status = new Label
            {
                Text = "●  Conectat",
                Location = new Point(24, 16),
                Size = new Size(96, 18),
                ForeColor = Color.FromArgb(16, 185, 129),
                Font = FontSmall
            };
            var separator1 = CreateFooterSeparator(126);
            var ip = new Label
            {
                Text = $"IP: {LocalIpAddress()}",
                Location = new Point(144, 16),
                Size = new Size(150, 18),
                ForeColor = MutedTextColor(),
                Font = FontSmall
            };
            var separator2 = CreateFooterSeparator(304);
            var roleLabel = new Label
            {
                Text = $"Rol: {role}",
                Location = new Point(322, 16),
                Size = new Size(140, 18),
                ForeColor = MutedTextColor(),
                Font = FontSmall
            };
            var version = new Label
            {
                Text = "LibraryDesk v2.1.0   © 2024",
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(panelFooter.Width - 224, 16),
                Size = new Size(200, 18),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = MutedTextColor(),
                Font = FontSmall
            };
            panelFooter.Resize += (s, e) => version.Location = new Point(panelFooter.Width - 224, 16);
            panelFooter.Controls.AddRange(new Control[] { status, separator1, ip, separator2, roleLabel, version });
        }

        private Panel CreateFooterSeparator(int x)
        {
            return new Panel
            {
                Location = new Point(x, 15),
                Size = new Size(1, 18),
                BackColor = BorderSoft
            };
        }

        private void RenderHome()
        {
            SetActivePage("home", "Acasa");
            ApplyShellTheme();
            panelContent.Controls.Clear();

            var books = _catalogService.GetAll().ToList();
            var myLoans = GetVisibleLoans(books);
            var overdue = myLoans.Count(b => b.DueDate.HasValue && b.DueDate.Value.Date < DateTime.Today);
            var dueSoon = myLoans.Count(b => b.DueDate.HasValue && b.DueDate.Value.Date <= DateTime.Today.AddDays(5));

            var hero = new RoundedPanel
            {
                Location = new Point(28, 22),
                Size = new Size(ContentWidth(), 116),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Primary,
                Radius = 14
            };
            hero.Controls.Add(new Label
            {
                Text = $"Bun venit, {_currentUser.FullName}",
                Location = new Point(24, 20),
                Size = new Size(520, 30),
                ForeColor = Color.White,
                Font = FontTitle
            });
            hero.Controls.Add(new Label
            {
                Text = dueSoon > 0
                    ? $"Ai {dueSoon} carte/carti cu termen apropiat. Verifica lista ta de imprumuturi."
                    : "Ai totul sub control. Descopera o carte noua din catalog.",
                Location = new Point(26, 58),
                Size = new Size(620, 22),
                ForeColor = Color.FromArgb(224, 231, 255),
                Font = FontBody
            });
            var heroButton = CreatePrimaryButton("Vezi catalogul", new Size(128, 34));
            heroButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            heroButton.Location = new Point(hero.Width - 156, 40);
            heroButton.Click += (s, e) => RenderCatalog();
            hero.Resize += (s, e) => heroButton.Location = new Point(hero.Width - 156, 40);
            hero.Controls.Add(heroButton);
            panelContent.Controls.Add(hero);

            var stats = new FlowLayoutPanel
            {
                Location = new Point(20, 154),
                Size = new Size(ContentWidth() + 16, 104),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                WrapContents = false
            };
            stats.Controls.Add(CreateStatCard("Imprumuturi active", myLoans.Count.ToString(), "Carti in lectura"));
            stats.Controls.Add(CreateStatCard("Carti in catalog", books.Count.ToString(), "Disponibile si imprumutate"));
            stats.Controls.Add(CreateStatCard("Restante", overdue.ToString(), overdue > 0 ? "Necesita returnare" : "Fara restante"));
            stats.Controls.Add(CreateStatCard("Rating mediu", AverageRating(books), "Pe baza catalogului"));
            panelContent.Controls.Add(stats);

            AddSectionTitle("Cartile imprumutate acum", 282, "Vezi toate", RenderMyLoans);
            var borrowed = new FlowLayoutPanel
            {
                Location = new Point(20, 322),
                Size = new Size(ContentWidth() + 16, 148),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoScroll = true,
                WrapContents = false
            };

            if (myLoans.Count == 0)
            {
                borrowed.Controls.Add(CreateEmptyCard("Nu ai imprumuturi active.", "Alege o carte din catalog pentru a incepe."));
            }
            else
            {
                foreach (var book in myLoans.Take(4))
                {
                    borrowed.Controls.Add(CreateLoanMiniCard(book));
                }
            }
            panelContent.Controls.Add(borrowed);

            AddSectionTitle("Recomandate pentru tine", 496, null, null);
            var recommendations = new FlowLayoutPanel
            {
                Location = new Point(20, 536),
                Size = new Size(ContentWidth() + 16, 138),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                WrapContents = false
            };

            var recommendedBooks = books
                .Where(b => !b.IsBorrowed)
                .OrderByDescending(b => b.Rating)
                .Take(3)
                .ToList();

            if (recommendedBooks.Count == 0)
            {
                recommendations.Controls.Add(CreateEmptyCard("Nu exista recomandari disponibile.", "Toate cartile par sa fie imprumutate."));
            }
            else
            {
                foreach (var book in recommendedBooks)
                {
                    recommendations.Controls.Add(CreateRecCard(book));
                }
            }
            panelContent.Controls.Add(recommendations);
        }

        private void RenderCatalog(string filter = "")
        {
            SetActivePage("catalog", "Catalog carti");
            ApplyShellTheme();
            panelContent.Controls.Clear();

            var top = new RoundedPanel
            {
                Location = new Point(28, 22),
                Size = new Size(ContentWidth(), 74),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = CardBackColor(),
                Radius = 12
            };
            top.Controls.Add(new Label
            {
                Text = "Cauta si imprumuta carti",
                Location = new Point(20, 14),
                Size = new Size(260, 22),
                Font = FontSection,
                ForeColor = TextStrong
            });
            top.Controls.Add(new Label
            {
                Text = "Catalogul ramane sincronizat cu datele existente.",
                Location = new Point(20, 39),
                Size = new Size(340, 20),
                ForeColor = MutedTextColor(),
                Font = FontSmall
            });

            FlowLayoutPanel? catalogFlow = null;
            var txtSearch = new TextBox
            {
                Text = filter,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(top.Width - 332, 22),
                Size = new Size(300, 26),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += (s, e) => PopulateCatalog(filterPanel: null, txtSearch.Text);
            top.Resize += (s, e) => txtSearch.Location = new Point(top.Width - 332, 22);
            top.Controls.Add(txtSearch);
            panelContent.Controls.Add(top);

            catalogFlow = new FlowLayoutPanel
            {
                Location = new Point(20, 116),
                Size = new Size(ContentWidth() + 16, panelContent.Height - 144),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(0, 0, 8, 20)
            };
            panelContent.Controls.Add(catalogFlow);
            PopulateCatalog(catalogFlow, filter);

            void PopulateCatalog(FlowLayoutPanel? filterPanel, string search)
            {
                var host = filterPanel ?? catalogFlow;
                if (host == null)
                {
                    return;
                }
                host.Controls.Clear();
                var normalized = search.Trim();
                var books = _catalogService.GetAll()
                    .Where(b => string.IsNullOrWhiteSpace(normalized)
                        || b.Title.Contains(normalized, StringComparison.OrdinalIgnoreCase)
                        || b.Author.Contains(normalized, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (books.Count == 0)
                {
                    host.Controls.Add(CreateEmptyCard("Nu am gasit carti.", "Incearca un alt titlu sau autor."));
                    return;
                }

                foreach (var book in books)
                {
                    host.Controls.Add(CreateCatalogCard(book));
                }
            }
        }

        private void RenderMyLoans()
        {
            SetActivePage("loans", "Imprumuturi");
            ApplyShellTheme();
            panelContent.Controls.Clear();

            var books = _catalogService.GetAll().ToList();
            var myLoans = GetVisibleLoans(books);
            var overdue = myLoans.Count(b => b.DueDate.HasValue && b.DueDate.Value.Date < DateTime.Today);
            var dueSoon = myLoans.Count(b => b.DueDate.HasValue && b.DueDate.Value.Date <= DateTime.Today.AddDays(7));

            var stats = new FlowLayoutPanel
            {
                Location = new Point(20, 22),
                Size = new Size(ContentWidth() + 16, 106),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = false
            };
            stats.Controls.Add(CreateLoanStatCard("Imprumuturi active", myLoans.Count.ToString(), Color.FromArgb(72, 105, 242)));
            stats.Controls.Add(CreateLoanStatCard("Scadente curand", dueSoon.ToString(), Color.FromArgb(249, 115, 22)));
            stats.Controls.Add(CreateLoanStatCard("Restante", overdue.ToString(), overdue > 0 ? Color.FromArgb(220, 38, 38) : Color.FromArgb(22, 163, 74)));
            stats.Controls.Add(CreateLoanStatCard("Carti citite", books.Count.ToString(), Color.FromArgb(34, 197, 94)));
            panelContent.Controls.Add(stats);

            var listCard = new RoundedPanel
            {
                Location = new Point(28, 150),
                Size = new Size(ContentWidth(), Math.Max(390, panelContent.ClientSize.Height - 178)),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = CardBackColor(),
                Radius = 12
            };
            listCard.Controls.Add(new Label
            {
                Text = "Imprumuturi active",
                Location = new Point(24, 20),
                Size = new Size(260, 26),
                ForeColor = StrongTextColor(),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            });
            listCard.Controls.Add(new Label
            {
                Text = $"{myLoans.Count} carti in lista ta",
                Location = new Point(24, 48),
                Size = new Size(260, 20),
                ForeColor = MutedTextColor(),
                Font = FontSmall
            });

            var loanList = new FlowLayoutPanel
            {
                Location = new Point(16, 82),
                Size = new Size(listCard.Width - 32, listCard.Height - 98),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 0, 8, 16)
            };

            if (myLoans.Count == 0)
            {
                loanList.Controls.Add(CreateEmptyCard("Nu ai imprumuturi active.", "Cartile imprumutate vor aparea aici."));
            }
            else
            {
                foreach (var book in myLoans)
                {
                    loanList.Controls.Add(CreateLoanDashboardRow(book));
                }
            }

            listCard.Controls.Add(loanList);
            panelContent.Controls.Add(listCard);
        }

        private void RenderProfile()
        {
            SetActivePage("profile", "Profil");
            ApplyShellTheme();
            panelContent.Controls.Clear();

            var books = _catalogService.GetAll().ToList();
            var myLoans = GetVisibleLoans(books);
            var availableFavorites = books
                .OrderByDescending(b => b.Rating)
                .Where(b => !myLoans.Any(l => l.Id == b.Id))
                .Take(3)
                .ToList();
            var dueSoon = myLoans.Count(b => b.DueDate.HasValue && b.DueDate.Value.Date <= DateTime.Today.AddDays(7));
            var points = 260 + myLoans.Count * 40 + availableFavorites.Count * 20;
            var contentWidth = ContentWidth();
            var gap = 20;
            var leftWidth = Math.Min(360, Math.Max(320, (contentWidth - gap) / 3));
            var rightX = 28 + leftWidth + gap;
            var rightWidth = Math.Max(420, contentWidth - leftWidth - gap);

            var identity = new RoundedPanel
            {
                Location = new Point(28, 22),
                Size = new Size(leftWidth, 236),
                BackColor = CardBackColor(),
                Radius = 10,
                Padding = new Padding(18)
            };
            var profileAvatar = new PictureBox
            {
                Location = new Point((leftWidth - 64) / 2, 28),
                Size = new Size(64, 64),
                BackColor = Primary,
                Cursor = Cursors.Hand,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            profileAvatar.Click += (s, e) => ChangeAvatar();
            LoadAvatarInto(profileAvatar, 64);
            identity.Controls.Add(profileAvatar);
            identity.Controls.Add(new Label
            {
                Text = _currentUser.FullName,
                Location = new Point(24, 104),
                Size = new Size(leftWidth - 48, 26),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = StrongTextColor(),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            });
            identity.Controls.Add(new Label
            {
                Text = string.IsNullOrWhiteSpace(_currentUser.Email) ? "Email necompletat" : _currentUser.Email,
                Location = new Point(24, 130),
                Size = new Size(leftWidth - 48, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = MutedTextColor()
            });
            identity.Controls.Add(CreateInfoLine("Username", _currentUser.Username, 172));
            identity.Controls.Add(CreateInfoLine("Rol", string.IsNullOrWhiteSpace(_currentUser.Role) ? "User" : _currentUser.Role, 198));
            panelContent.Controls.Add(identity);

            var settingsCard = new RoundedPanel
            {
                Location = new Point(28, 278),
                Size = new Size(leftWidth, 224),
                BackColor = CardBackColor(),
                Radius = 10
            };
            settingsCard.Controls.Add(new Label
            {
                Text = "Setari",
                Location = new Point(20, 18),
                Size = new Size(180, 24),
                ForeColor = StrongTextColor(),
                Font = FontSection
            });
            settingsCard.Controls.Add(new Panel { Location = new Point(20, 52), Size = new Size(leftWidth - 40, 1), BackColor = BorderSoft });
            var chkEmail = new CheckBox { Text = "Notificari email", Location = new Point(20, 70), Size = new Size(leftWidth - 40, 24), Checked = true, ForeColor = StrongTextColor(), Font = FontSmall };
            var chkRenew = new CheckBox { Text = "Reinnoire automata", Location = new Point(20, 98), Size = new Size(leftWidth - 40, 24), ForeColor = StrongTextColor(), Font = FontSmall };
            var btnAvatar = CreateHeaderButton("Schimba poza", leftWidth - 40);
            btnAvatar.Location = new Point(20, 132);
            btnAvatar.Click += (s, e) => ChangeAvatar();
            var btnUsername = CreatePrimaryButton("Salveaza", new Size(86, 30));
            btnUsername.Location = new Point(leftWidth - btnUsername.Width - 20, 174);
            var usernameX = 20;
            var usernameWidth = Math.Max(80, btnUsername.Left - usernameX - 10);
            var txtUsername = new TextBox
            {
                Text = _currentUser.Username,
                Location = new Point(usernameX, 176),
                Size = new Size(usernameWidth, 28),
                BorderStyle = BorderStyle.FixedSingle
            };
            btnUsername.Click += (s, e) => SaveUsername(txtUsername.Text.Trim());
            settingsCard.Controls.AddRange(new Control[] { chkEmail, chkRenew, btnAvatar, txtUsername, btnUsername });
            panelContent.Controls.Add(settingsCard);

            var statY = 22;
            var statWidth = Math.Max(132, (rightWidth - 36) / 4);
            panelContent.Controls.Add(CreateProfileStatCard("Carti citite", books.Count.ToString(), rightX, statY, statWidth, Color.FromArgb(34, 197, 94)));
            panelContent.Controls.Add(CreateProfileStatCard("Imprumuturi active", myLoans.Count.ToString(), rightX + statWidth + 12, statY, statWidth, Primary));
            panelContent.Controls.Add(CreateProfileStatCard("Scadente curand", dueSoon.ToString(), rightX + (statWidth + 12) * 2, statY, statWidth, Color.FromArgb(249, 115, 22)));
            panelContent.Controls.Add(CreateProfileStatCard("Puncte", points.ToString(), rightX + (statWidth + 12) * 3, statY, statWidth, Color.FromArgb(168, 85, 247)));

            var loansCard = new RoundedPanel
            {
                Location = new Point(rightX, 140),
                Size = new Size(rightWidth, 236),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = CardBackColor(),
                Radius = 10
            };
            loansCard.Controls.Add(new Label { Text = "Imprumuturi active", Location = new Point(20, 18), Size = new Size(250, 24), ForeColor = StrongTextColor(), Font = FontSection });
            var loansFlow = new FlowLayoutPanel
            {
                Location = new Point(14, 54),
                Size = new Size(rightWidth - 28, 164),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 0, 8, 8)
            };
            if (myLoans.Count == 0)
            {
                loansFlow.Controls.Add(CreateMiniInfoCard("Nu ai imprumuturi active", "Alege o carte din catalog", Color.FromArgb(96, 165, 250)));
            }
            else
            {
                foreach (var loan in myLoans.Take(4))
                {
                    loansFlow.Controls.Add(CreateProfileBookRow(loan, rightWidth - 60));
                }
            }
            loansCard.Controls.Add(loansFlow);
            panelContent.Controls.Add(loansCard);

            var favoritesCard = new RoundedPanel
            {
                Location = new Point(rightX, 396),
                Size = new Size(rightWidth, 162),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = CardBackColor(),
                Radius = 10
            };
            favoritesCard.Controls.Add(new Label { Text = "Carti favorite", Location = new Point(20, 18), Size = new Size(250, 24), ForeColor = StrongTextColor(), Font = FontSection });
            var favoritesFlow = new FlowLayoutPanel { Location = new Point(14, 54), Size = new Size(rightWidth - 28, 90), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, WrapContents = false, AutoScroll = true };
            foreach (var favorite in availableFavorites)
            {
                favoritesFlow.Controls.Add(CreateFavoriteCard(favorite.Title, favorite.Author, Color.FromArgb(124, 58, 237)));
            }
            if (availableFavorites.Count == 0)
            {
                favoritesFlow.Controls.Add(CreateMiniInfoCard("Fara favorite disponibile", "Catalogul este gol sau imprumutat", Color.FromArgb(124, 58, 237)));
            }
            favoritesCard.Controls.Add(favoritesFlow);
            panelContent.Controls.Add(favoritesCard);

            var activityCard = new RoundedPanel
            {
                Location = new Point(rightX, 578),
                Size = new Size(rightWidth, 140),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = CardBackColor(),
                Radius = 10
            };
            activityCard.Controls.Add(new Label { Text = "Activitate recenta", Location = new Point(20, 18), Size = new Size(250, 24), ForeColor = StrongTextColor(), Font = FontSection });
            var activityY = 58;
            var recentLoans = myLoans.Take(3).ToList();
            if (recentLoans.Count == 0)
            {
                activityCard.Controls.Add(CreateActivityRow("Profil actualizat", DateTime.Today.ToString("dd MMM yyyy"), activityY, rightWidth));
            }
            else
            {
                foreach (var loan in recentLoans)
                {
                    activityCard.Controls.Add(CreateActivityRow($"Imprumutat - {loan.Title}", loan.DueDate?.ToString("dd MMM yyyy") ?? "Azi", activityY, rightWidth));
                    activityY += 34;
                }
            }
            panelContent.Controls.Add(activityCard);

            var controlsCard = new RoundedPanel
            {
                Location = new Point(28, 522),
                Size = new Size(leftWidth, 160),
                BackColor = CardBackColor(),
                Radius = 10
            };
            controlsCard.Controls.Add(new Label { Text = "Preferinte", Location = new Point(20, 18), Size = new Size(180, 22), ForeColor = StrongTextColor(), Font = FontSection });
            controlsCard.Controls.Add(new Label { Text = "Limba", Location = new Point(20, 52), Size = new Size(80, 20), ForeColor = MutedTextColor(), Font = FontSmall });
            var cbLanguage = new ComboBox { Location = new Point(110, 50), Size = new Size(leftWidth - 140, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cbLanguage.Items.AddRange(new object[] { "Romana", "English" });
            cbLanguage.SelectedItem = _settingsService.Get().Language == "en" ? "English" : "Romana";
            cbLanguage.SelectedIndexChanged += (s, e) =>
            {
                var settings = _settingsService.Get();
                settings.Language = cbLanguage.SelectedItem?.ToString() == "English" ? "en" : "ro";
                _settingsService.Save(settings);
                MessageBox.Show("Limba a fost salvata.", "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            controlsCard.Controls.Add(new Label { Text = "Tema", Location = new Point(20, 92), Size = new Size(80, 20), ForeColor = MutedTextColor(), Font = FontSmall });
            var cbTheme = new ComboBox { Location = new Point(110, 90), Size = new Size(leftWidth - 140, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cbTheme.Items.AddRange(new object[] { "Light", "Dark" });
            cbTheme.SelectedItem = _isDarkMode ? "Dark" : "Light";
            cbTheme.SelectedIndexChanged += (s, e) =>
            {
                var settings = _settingsService.Get();
                settings.Theme = cbTheme.SelectedItem?.ToString() ?? "Light";
                _settingsService.Save(settings);
                _isDarkMode = string.Equals(settings.Theme, "Dark", StringComparison.OrdinalIgnoreCase);
                RefreshActivePage();
            };
            controlsCard.Controls.AddRange(new Control[] { cbLanguage, cbTheme });
            panelContent.Controls.Add(controlsCard);
        }

        private Control CreateStatCard(string title, string value, string subtitle)
        {
            var card = new RoundedPanel
            {
                Size = new Size(244, 86),
                BackColor = CardBackColor(),
                Margin = new Padding(8),
                Radius = 12
            };
            card.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(16, 12),
                Size = new Size(205, 18),
                ForeColor = TextMuted,
                Font = FontSmall
            });
            card.Controls.Add(new Label
            {
                Text = value,
                Location = new Point(16, 32),
                Size = new Size(90, 32),
                ForeColor = StrongTextColor(),
                Font = new Font("Segoe UI", 19F, FontStyle.Bold)
            });
            card.Controls.Add(new Label
            {
                Text = subtitle,
                Location = new Point(116, 42),
                Size = new Size(115, 18),
                ForeColor = PrimaryDark,
                Font = FontSmall
            });
            return card;
        }

        private Control CreateProfileStatCard(string title, string value, int x, int y, int width, Color accent)
        {
            var card = new RoundedPanel
            {
                Location = new Point(x, y),
                Size = new Size(width, 96),
                BackColor = CardBackColor(),
                Radius = 10
            };
            card.Controls.Add(new Label
            {
                Text = value,
                Location = new Point(10, 28),
                Size = new Size(width - 20, 28),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = accent,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold)
            });
            card.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(6, 58),
                Size = new Size(width - 12, 28),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = MutedTextColor(),
                Font = FontSmall
            });
            card.Controls.Add(new RoundedPanel
            {
                Location = new Point((width - 28) / 2, 12),
                Size = new Size(28, 28),
                BackColor = Color.FromArgb(239, 246, 255),
                Radius = 14
            });
            return card;
        }

        private Control CreateLoanStatCard(string title, string value, Color accent)
        {
            var card = new RoundedPanel
            {
                Size = new Size(190, 88),
                BackColor = CardBackColor(),
                Margin = new Padding(8),
                Radius = 12
            };
            card.Controls.Add(new Label
            {
                Text = value,
                Location = new Point(16, 20),
                Size = new Size(72, 30),
                ForeColor = accent,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold)
            });
            card.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(16, 54),
                Size = new Size(150, 20),
                ForeColor = MutedTextColor(),
                Font = FontSmall
            });
            return card;
        }

        private Control CreateLoanDashboardRow(Book book)
        {
            var row = new RoundedPanel
            {
                Size = new Size(Math.Max(690, ContentWidth() - 52), 96),
                BackColor = _isDarkMode ? Color.FromArgb(15, 23, 42) : Color.FromArgb(248, 250, 252),
                Margin = new Padding(8),
                Radius = 10
            };

            var coverColor = DueColor(book);
            row.Controls.Add(new RoundedPanel
            {
                Location = new Point(18, 16),
                Size = new Size(46, 64),
                BackColor = coverColor,
                Radius = 6
            });
            row.Controls.Add(new Label
            {
                Text = SafeText(book.Title, "Carte"),
                Location = new Point(82, 18),
                Size = new Size(310, 24),
                ForeColor = StrongTextColor(),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            });
            row.Controls.Add(new Label
            {
                Text = SafeText(book.Author, "Autor necunoscut"),
                Location = new Point(82, 42),
                Size = new Size(310, 20),
                ForeColor = MutedTextColor(),
                Font = FontSmall
            });
            row.Controls.Add(new Label
            {
                Text = book.DueDate.HasValue ? $"Scadenta: {book.DueDate:dd MMM yyyy}" : "Scadenta necompletata",
                Location = new Point(82, 64),
                Size = new Size(260, 18),
                ForeColor = DueColor(book),
                Font = FontSmall
            });

            var days = DaysLeft(book);
            var badgeText = days < 0 ? $"{Math.Abs(days)} zile restanta" : $"{days} zile ramase";
            var badge = new RoundedPanel
            {
                Location = new Point(row.Width - 246, 24),
                Size = new Size(104, 42),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = days < 0 ? Color.FromArgb(254, 226, 226) : Color.FromArgb(220, 252, 231),
                Radius = 10
            };
            badge.Controls.Add(new Label
            {
                Text = days < 0 ? Math.Abs(days).ToString() : days.ToString(),
                Location = new Point(0, 4),
                Size = new Size(104, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = days < 0 ? Color.FromArgb(220, 38, 38) : Color.FromArgb(22, 101, 52),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            });
            badge.Controls.Add(new Label
            {
                Text = days < 0 ? "zile restanta" : "zile ramase",
                Location = new Point(0, 22),
                Size = new Size(104, 16),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = days < 0 ? Color.FromArgb(220, 38, 38) : Color.FromArgb(22, 101, 52),
                Font = new Font("Segoe UI", 7F, FontStyle.Bold)
            });

            var btnReturn = CreatePrimaryButton("Returneaza", new Size(112, 32));
            btnReturn.Location = new Point(row.Width - 126, 29);
            btnReturn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReturn.Click += (s, e) =>
            {
                book.IsBorrowed = false;
                book.BorrowedBy = null;
                book.DueDate = null;
                _catalogService.Update(book);
                RenderMyLoans();
            };

            row.Controls.Add(badge);
            row.Controls.Add(btnReturn);
            return row;
        }

        private Control CreateProfileBookCard(string title, string author, string subtitle, Color accent)
        {
            var card = new RoundedPanel
            {
                Size = new Size(218, 74),
                BackColor = _isDarkMode ? Color.FromArgb(15, 23, 42) : Color.FromArgb(248, 250, 252),
                Margin = new Padding(8),
                Radius = 8
            };
            card.Controls.Add(new RoundedPanel { Location = new Point(14, 16), Size = new Size(36, 42), BackColor = accent, Radius = 4 });
            card.Controls.Add(new Label { Text = title, Location = new Point(62, 12), Size = new Size(140, 18), ForeColor = StrongTextColor(), Font = new Font("Segoe UI", 8F, FontStyle.Bold) });
            card.Controls.Add(new Label { Text = author, Location = new Point(62, 30), Size = new Size(140, 18), ForeColor = MutedTextColor(), Font = FontSmall });
            card.Controls.Add(new Label { Text = subtitle, Location = new Point(62, 50), Size = new Size(146, 16), ForeColor = MutedTextColor(), Font = new Font("Segoe UI", 7F) });
            return card;
        }

        private Control CreateProfileBookRow(Book book, int width)
        {
            var row = new RoundedPanel
            {
                Size = new Size(Math.Max(360, width), 74),
                BackColor = _isDarkMode ? Color.FromArgb(15, 23, 42) : Color.FromArgb(248, 250, 252),
                Margin = new Padding(8, 4, 8, 6),
                Radius = 8
            };
            row.Controls.Add(new RoundedPanel
            {
                Location = new Point(14, 14),
                Size = new Size(36, 46),
                BackColor = Color.FromArgb(80, 180, 216),
                Radius = 5
            });
            row.Controls.Add(new Label
            {
                Text = SafeText(book.Title, "Carte"),
                Location = new Point(64, 12),
                Size = new Size(row.Width - 260, 22),
                ForeColor = StrongTextColor(),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            });
            row.Controls.Add(new Label
            {
                Text = SafeText(book.Author, "Autor necunoscut"),
                Location = new Point(64, 36),
                Size = new Size(row.Width - 260, 18),
                ForeColor = MutedTextColor(),
                Font = FontSmall
            });
            row.Controls.Add(new Label
            {
                Text = DueText(book),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(row.Width - 176, 26),
                Size = new Size(150, 20),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = DueColor(book),
                Font = FontSmall
            });
            return row;
        }

        private Control CreateFavoriteCard(string title, string author, Color accent)
        {
            var card = new RoundedPanel
            {
                Size = new Size(132, 92),
                BackColor = _isDarkMode ? Color.FromArgb(15, 23, 42) : Color.FromArgb(248, 250, 252),
                Margin = new Padding(8),
                Radius = 8
            };
            card.Controls.Add(new RoundedPanel { Location = new Point(48, 14), Size = new Size(34, 40), BackColor = accent, Radius = 4 });
            card.Controls.Add(new Label { Text = title, Location = new Point(10, 58), Size = new Size(112, 16), TextAlign = ContentAlignment.MiddleCenter, ForeColor = StrongTextColor(), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) });
            card.Controls.Add(new Label { Text = author, Location = new Point(10, 74), Size = new Size(112, 14), TextAlign = ContentAlignment.MiddleCenter, ForeColor = MutedTextColor(), Font = new Font("Segoe UI", 7F) });
            return card;
        }

        private Control CreateMiniInfoCard(string title, string subtitle, Color accent)
        {
            var card = new RoundedPanel
            {
                Size = new Size(240, 74),
                BackColor = _isDarkMode ? Color.FromArgb(15, 23, 42) : Color.FromArgb(248, 250, 252),
                Margin = new Padding(8),
                Radius = 8
            };
            card.Controls.Add(new RoundedPanel { Location = new Point(14, 18), Size = new Size(30, 36), BackColor = accent, Radius = 4 });
            card.Controls.Add(new Label { Text = title, Location = new Point(58, 18), Size = new Size(160, 18), ForeColor = StrongTextColor(), Font = new Font("Segoe UI", 8F, FontStyle.Bold) });
            card.Controls.Add(new Label { Text = subtitle, Location = new Point(58, 40), Size = new Size(170, 18), ForeColor = MutedTextColor(), Font = FontSmall });
            return card;
        }

        private Control CreateActivityRow(string text, string date, int y, int width)
        {
            var row = new Panel
            {
                Location = new Point(20, y),
                Size = new Size(Math.Max(320, width - 40), 28),
                BackColor = Color.Transparent
            };
            row.Controls.Add(new Label { Text = text, Location = new Point(0, 4), Size = new Size(row.Width - 120, 18), ForeColor = StrongTextColor(), Font = FontSmall });
            row.Controls.Add(new Label { Text = date, Location = new Point(row.Width - 112, 4), Size = new Size(104, 18), TextAlign = ContentAlignment.MiddleRight, ForeColor = MutedTextColor(), Font = new Font("Segoe UI", 7F) });
            return row;
        }

        private Control CreateLoanMiniCard(Book book)
        {
            var card = new RoundedPanel
            {
                Size = new Size(284, 116),
                BackColor = CardBackColor(),
                Margin = new Padding(8),
                Radius = 12
            };
            card.Controls.Add(CreateBookCover(book, new Point(16, 18), new Size(38, 50)));
            card.Controls.Add(new Label
            {
                Text = book.Title,
                Location = new Point(66, 18),
                Size = new Size(194, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = StrongTextColor()
            });
            card.Controls.Add(new Label
            {
                Text = book.Author,
                Location = new Point(66, 40),
                Size = new Size(194, 18),
                Font = FontSmall,
                ForeColor = MutedTextColor()
            });
            card.Controls.Add(new Label
            {
                Text = DueText(book),
                Location = new Point(66, 72),
                Size = new Size(194, 18),
                Font = FontSmall,
                ForeColor = DueColor(book)
            });
            return card;
        }

        private Control CreateCatalogCard(Book book)
        {
            var card = new RoundedPanel
            {
                Size = new Size(258, 168),
                BackColor = CardBackColor(),
                Margin = new Padding(8),
                Radius = 12
            };
            card.Controls.Add(CreateBookCover(book, new Point(16, 18), new Size(38, 50)));
            card.Controls.Add(new Label
            {
                Text = book.Title,
                Location = new Point(66, 18),
                Size = new Size(170, 38),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = StrongTextColor()
            });
            card.Controls.Add(new Label
            {
                Text = book.Author,
                Location = new Point(66, 58),
                Size = new Size(170, 18),
                Font = FontSmall,
                ForeColor = MutedTextColor()
            });
            card.Controls.Add(new Label
            {
                Text = $"Rating {book.Rating:0.0}",
                Location = new Point(16, 94),
                Size = new Size(86, 20),
                Font = FontSmall,
                ForeColor = Color.FromArgb(180, 83, 9)
            });
            card.Controls.Add(new Label
            {
                Text = book.IsBorrowed ? "Imprumutata" : "Disponibila",
                Location = new Point(118, 94),
                Size = new Size(120, 20),
                Font = FontSmall,
                ForeColor = book.IsBorrowed ? Color.FromArgb(185, 28, 28) : Color.FromArgb(22, 163, 74)
            });

            var btnBorrow = CreatePrimaryButton(book.IsBorrowed ? "Indisponibila" : "Imprumuta", new Size(222, 32));
            btnBorrow.Location = new Point(16, 124);
            btnBorrow.Enabled = !book.IsBorrowed;
            btnBorrow.BackColor = book.IsBorrowed ? Color.FromArgb(203, 213, 225) : Primary;
            btnBorrow.Click += (s, e) =>
            {
                if (!book.IsBorrowed)
                {
                    book.IsBorrowed = true;
                    book.BorrowedBy = _currentUser.FullName;
                    book.DueDate = DateTime.Today.AddDays(14);
                    _catalogService.Update(book);
                    RenderCatalog();
                }
                else
                {
                    MessageBox.Show("Cartea este deja imprumutata.", "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            card.Controls.Add(btnBorrow);
            return card;
        }

        private Control CreateLoanRow(Book book)
        {
            var row = new RoundedPanel
            {
                Size = new Size(Math.Max(680, ContentWidth() - 16), 96),
                BackColor = CardBackColor(),
                Margin = new Padding(8),
                Radius = 12
            };
            row.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            row.Controls.Add(CreateBookCover(book, new Point(18, 20), new Size(38, 50)));
            row.Controls.Add(new Label
            {
                Text = book.Title,
                Location = new Point(72, 18),
                Size = new Size(330, 24),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = StrongTextColor()
            });
            row.Controls.Add(new Label
            {
                Text = book.Author,
                Location = new Point(72, 44),
                Size = new Size(330, 18),
                Font = FontSmall,
                ForeColor = MutedTextColor()
            });
            row.Controls.Add(new Label
            {
                Text = DueText(book),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(row.Width - 308, 36),
                Size = new Size(160, 22),
                Font = FontSmall,
                ForeColor = DueColor(book)
            });
            var btnReturn = CreatePrimaryButton("Returneaza", new Size(112, 32));
            btnReturn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReturn.Location = new Point(row.Width - 132, 32);
            btnReturn.Click += (s, e) =>
            {
                book.IsBorrowed = false;
                book.BorrowedBy = null;
                book.DueDate = null;
                _catalogService.Update(book);
                RenderMyLoans();
            };
            row.Controls.Add(btnReturn);
            return row;
        }

        private Control CreateRecCard(Book book)
        {
            var card = new RoundedPanel
            {
                Size = new Size(318, 104),
                BackColor = CardBackColor(),
                Margin = new Padding(8),
                Radius = 12
            };
            card.Controls.Add(CreateBookCover(book, new Point(16, 18), new Size(38, 50)));
            card.Controls.Add(new Label
            {
                Text = book.Title,
                Location = new Point(66, 18),
                Size = new Size(190, 22),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = StrongTextColor()
            });
            card.Controls.Add(new Label
            {
                Text = book.Author,
                Location = new Point(66, 42),
                Size = new Size(190, 18),
                Font = FontSmall,
                ForeColor = MutedTextColor()
            });
            card.Controls.Add(new Label
            {
                Text = $"Rating {book.Rating:0.0}",
                Location = new Point(66, 70),
                Size = new Size(100, 18),
                Font = FontSmall,
                ForeColor = Color.FromArgb(180, 83, 9)
            });
            return card;
        }

        private Control CreateEmptyCard(string title, string subtitle)
        {
            var card = new RoundedPanel
            {
                Size = new Size(360, 104),
                BackColor = CardBackColor(),
                Margin = new Padding(8),
                Radius = 12
            };
            card.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(18, 22),
                Size = new Size(310, 22),
                Font = FontSection,
                ForeColor = StrongTextColor()
            });
            card.Controls.Add(new Label
            {
                Text = subtitle,
                Location = new Point(18, 50),
                Size = new Size(315, 20),
                Font = FontSmall,
                ForeColor = MutedTextColor()
            });
            return card;
        }

        private Button CreateNavButton(string text, int y)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(16, y),
                Size = new Size(198, 40),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(203, 213, 225),
                BackColor = SidebarBackground,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 67);
            return button;
        }

        private Button CreateHeaderButton(string text, int width)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(width, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = TextStrong,
                Font = FontSmall,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = BorderSoft;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
            return button;
        }

        private Button CreatePrimaryButton(string text, Size size)
        {
            var button = new Button
            {
                Text = text,
                Size = size,
                FlatStyle = FlatStyle.Flat,
                BackColor = Primary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = PrimaryDark;
            return button;
        }

        private Control CreateBookCover(Book book, Point location, Size size)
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
                        BackColor = Color.FromArgb(239, 246, 255),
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

            var mark = new RoundedPanel
            {
                Location = location,
                Size = size,
                BackColor = Color.FromArgb(239, 246, 255),
                Radius = 8
            };
            mark.Controls.Add(new Label
            {
                Text = "BK",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = PrimaryDark,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold)
            });
            return mark;
        }

        private Control CreateInfoLine(string label, string value, int y)
        {
            var line = new Label
            {
                Text = $"{label}: {value}",
                Location = new Point(28, y),
                Size = new Size(480, 22),
                ForeColor = StrongTextColor(),
                Font = FontBody
            };
            return line;
        }

        private void ChangeAvatar()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Alege poza de profil",
                Filter = "Imagini|*.png;*.jpg;*.jpeg;*.bmp;*.gif"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            var settings = _settingsService.Get();
            settings.UserAvatarPath = dialog.FileName;
            _settingsService.Save(settings);
            LoadAvatarInto(pbSidebarAvatar, 38);
            if (_activePage == "profile")
            {
                RenderProfile();
            }
        }

        private void LoadAvatarInto(PictureBox target, int size)
        {
            target.Image?.Dispose();
            var path = _settingsService.Get().UserAvatarPath;
            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                using var image = Image.FromFile(path);
                target.Image = new Bitmap(image, new Size(size, size));
            }
            else
            {
                target.Image = CreateInitialsAvatar(_currentUser.FullName, size);
            }

            using var regionPath = new GraphicsPath();
            regionPath.AddEllipse(0, 0, target.Width, target.Height);
            target.Region = new Region(regionPath);
        }

        private Bitmap CreateInitialsAvatar(string name, int size)
        {
            var bitmap = new Bitmap(size, size);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.Transparent);
            using var background = new SolidBrush(Primary);
            graphics.FillEllipse(background, 0, 0, size - 1, size - 1);
            using var textBrush = new SolidBrush(Color.White);
            using var font = new Font("Segoe UI", Math.Max(10, size / 3), FontStyle.Bold);
            var initials = Initials(name);
            var textSize = graphics.MeasureString(initials, font);
            graphics.DrawString(initials, font, textBrush, (size - textSize.Width) / 2, (size - textSize.Height) / 2);
            return bitmap;
        }

        private Bitmap CreateBrandLogo(int width, int height)
        {
            var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.Transparent);

            var yellow = Color.FromArgb(255, 196, 0);
            using var pen = new Pen(yellow, 2.2F);
            int iconX = (width - 58) / 2;
            int iconY = 8;
            var leftPage = new Rectangle(iconX + 5, iconY + 2, 22, 27);
            var rightPage = new Rectangle(iconX + 30, iconY + 2, 22, 27);
            graphics.DrawRectangle(pen, leftPage);
            graphics.DrawRectangle(pen, rightPage);
            graphics.DrawLine(pen, iconX + 29, iconY + 4, iconX + 29, iconY + 33);
            graphics.DrawLine(pen, iconX + 2, iconY + 32, iconX + 56, iconY + 32);

            using var brush = new SolidBrush(yellow);
            using var font = new Font("Segoe UI", 18F, FontStyle.Bold);
            var text = "LibraryDesk";
            var textSize = graphics.MeasureString(text, font);
            graphics.DrawString(text, font, brush, (width - textSize.Width) / 2, 42);
            return bitmap;
        }

        private void SaveUsername(string newUsername)
        {
            if (string.IsNullOrWhiteSpace(newUsername))
            {
                MessageBox.Show("Username-ul nu poate fi gol.", "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.Equals(newUsername, _currentUser.Username, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Username-ul este deja acesta.", "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using var conn = new DbConnection().GetConnection();
                conn.Open();
                using var cmd = new MySqlCommand("UPDATE users SET Username = @newUsername WHERE Username = @oldUsername", conn);
                cmd.Parameters.AddWithValue("@newUsername", newUsername);
                cmd.Parameters.AddWithValue("@oldUsername", _currentUser.Username);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Username-ul local s-a schimbat, dar baza de date nu a putut fi actualizata: " + ex.Message, "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            _currentUser.Username = newUsername;
            MessageBox.Show("Username actualizat.", "LibraryDesk", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RenderProfile();
        }

        private void AddSectionTitle(string title, int y, string? actionText, Action? action)
        {
            panelContent.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(28, y),
                Size = new Size(300, 24),
                Font = FontSection,
                ForeColor = TextStrong
            });

            if (actionText == null || action == null)
            {
                return;
            }

            var link = new Button
            {
                Text = actionText,
                Location = new Point(ContentWidth() - 72, y - 2),
                Size = new Size(112, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = AppBackground,
                ForeColor = PrimaryDark,
                Font = FontSmall,
                Cursor = Cursors.Hand
            };
            link.FlatAppearance.BorderSize = 0;
            link.Click += (s, e) => action();
            panelContent.Controls.Add(link);
        }

        private void SetActivePage(string page, string title)
        {
            _activePage = page;
            lblPageTitle.Text = title;
            foreach (var button in new[] { btnHome, btnCatalog, btnMyLoans, btnProfile })
            {
                button.BackColor = SidebarBackground;
                button.ForeColor = Color.FromArgb(203, 213, 225);
            }

            var activeButton = page switch
            {
                "catalog" => btnCatalog,
                "loans" => btnMyLoans,
                "profile" => btnProfile,
                _ => btnHome
            };
            activeButton.BackColor = SidebarActive;
            activeButton.ForeColor = Color.White;
        }

        private void RefreshActivePage()
        {
            switch (_activePage)
            {
                case "catalog":
                    RenderCatalog();
                    break;
                case "loans":
                    RenderMyLoans();
                    break;
                case "profile":
                    RenderProfile();
                    break;
                default:
                    RenderHome();
                    break;
            }
        }

        private void Logout()
        {
            var login = new LoginForm();
            login.Show();
            Close();
        }

        private void ApplyShellTheme()
        {
            BackColor = PageBackColor();
            panelSidebar.BackColor = SidebarBackColor();
            panelHeader.BackColor = HeaderBackColor();
            panelContent.BackColor = PageBackColor();
            panelFooter.BackColor = HeaderBackColor();
            lblPageTitle.ForeColor = StrongTextColor();
            lblUserName.ForeColor = MutedTextColor();

            foreach (var button in new[] { btnHome, btnCatalog, btnMyLoans, btnProfile })
            {
                if (button.BackColor != SidebarActive)
                {
                    button.BackColor = SidebarBackColor();
                }
            }
        }

        private bool IsLoanedByCurrentUser(Book book)
        {
            return book.IsBorrowed && string.Equals(book.BorrowedBy, _currentUser.FullName, StringComparison.OrdinalIgnoreCase);
        }

        private List<Book> GetVisibleLoans(IReadOnlyCollection<Book> books)
        {
            var mine = books.Where(IsLoanedByCurrentUser).ToList();
            if (mine.Count > 0)
            {
                return mine;
            }

            // Fallback for sample/demo data where BorrowedBy may not match the logged-in DB user name.
            return books.Where(book => book.IsBorrowed).ToList();
        }

        private int ContentWidth()
        {
            return Math.Max(720, panelContent.ClientSize.Width - panelContent.Padding.Left - panelContent.Padding.Right);
        }

        private Color PageBackColor()
        {
            return _isDarkMode ? Color.FromArgb(15, 23, 42) : AppBackground;
        }

        private Color HeaderBackColor()
        {
            return _isDarkMode ? Color.FromArgb(24, 34, 56) : Color.White;
        }

        private Color SidebarBackColor()
        {
            return _isDarkMode ? Color.FromArgb(11, 18, 32) : SidebarBackground;
        }

        private Color CardBackColor()
        {
            return _isDarkMode ? Color.FromArgb(30, 41, 59) : Color.White;
        }

        private Color StrongTextColor()
        {
            return _isDarkMode ? Color.FromArgb(241, 245, 249) : TextStrong;
        }

        private Color MutedTextColor()
        {
            return _isDarkMode ? Color.FromArgb(148, 163, 184) : TextMuted;
        }

        private static string AverageRating(IReadOnlyCollection<Book> books)
        {
            return books.Count == 0 ? "0.0" : books.Average(b => b.Rating).ToString("0.0");
        }

        private static string DueText(Book book)
        {
            if (!book.DueDate.HasValue)
            {
                return "Fara scadenta";
            }

            var days = (book.DueDate.Value.Date - DateTime.Today).Days;
            if (days < 0)
            {
                return $"Restanta de {Math.Abs(days)} zile";
            }

            return days == 0 ? "Scadenta azi" : $"Scadenta in {days} zile";
        }

        private static int DaysLeft(Book book)
        {
            return book.DueDate.HasValue ? (book.DueDate.Value.Date - DateTime.Today).Days : 0;
        }

        private static string SafeText(string? text, string fallback)
        {
            return string.IsNullOrWhiteSpace(text) ? fallback : text;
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

        private static Color DueColor(Book book)
        {
            if (!book.DueDate.HasValue)
            {
                return TextMuted;
            }

            var days = (book.DueDate.Value.Date - DateTime.Today).Days;
            if (days < 0)
            {
                return Color.FromArgb(185, 28, 28);
            }

            return days <= 3 ? Color.FromArgb(180, 83, 9) : Color.FromArgb(22, 163, 74);
        }

        private static string Initials(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "U";
            }

            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return string.Concat(parts.Take(2).Select(p => char.ToUpperInvariant(p[0])));
        }

        private sealed class RoundedPanel : Panel
        {
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public int Radius { get; set; } = 12;

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                using var path = RoundedRectangle(ClientRectangle, Radius);
                Region = new Region(path);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(BorderSoft);
                e.Graphics.DrawPath(pen, path);
            }

            private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
            {
                var path = new GraphicsPath();
                var diameter = radius * 2;
                var rect = new Rectangle(bounds.Location, new Size(diameter, diameter));

                path.AddArc(rect, 180, 90);
                rect.X = bounds.Right - diameter - 1;
                path.AddArc(rect, 270, 90);
                rect.Y = bounds.Bottom - diameter - 1;
                path.AddArc(rect, 0, 90);
                rect.X = bounds.Left;
                path.AddArc(rect, 90, 90);
                path.CloseFigure();
                return path;
            }
        }
    }
}
