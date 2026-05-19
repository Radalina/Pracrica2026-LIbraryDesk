namespace Library.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlContainer = new System.Windows.Forms.Panel();
            this.lblBookIcon = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnShowPass = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblNoAccount = new System.Windows.Forms.Label();
            this.lnkRegister = new System.Windows.Forms.LinkLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.pnlContainer.SuspendLayout();
            this.SuspendLayout();

            // Form principal
            this.BackColor = System.Drawing.Color.FromArgb(15, 20, 30);
            this.ClientSize = new System.Drawing.Size(500, 700);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // Panelul central (Card-ul)
            this.pnlContainer.BackColor = System.Drawing.Color.FromArgb(24, 30, 42);
            this.pnlContainer.Location = new System.Drawing.Point(40, 60);
            this.pnlContainer.Size = new System.Drawing.Size(420, 580);
            this.pnlContainer.Anchor = System.Windows.Forms.AnchorStyles.None;

            // Header: LibraryDesk și Cartea
            this.lblBookIcon.Text = "📖";
            this.lblBookIcon.Font = new System.Drawing.Font("Segoe UI", 35F);
            this.lblBookIcon.ForeColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.lblBookIcon.Size = new System.Drawing.Size(420, 60);
            this.lblBookIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBookIcon.Location = new System.Drawing.Point(0, 30);

            this.lblTitle.Text = "LibraryDesk";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.lblTitle.Size = new System.Drawing.Size(420, 45);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Location = new System.Drawing.Point(0, 90);

            // Texte de întâmpinare
            this.lblWelcome.Text = "Bine ai revenit!";
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Size = new System.Drawing.Size(420, 30);
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWelcome.Location = new System.Drawing.Point(0, 140);

            this.lblSubtitle.Text = "Introdu datele tale pentru a te conecta";
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Size = new System.Drawing.Size(420, 20);
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSubtitle.Location = new System.Drawing.Point(0, 170);

            // Câmp Utilizator (Text sus, casetă jos)
            this.lblUsername.Text = "Utilizator";
            this.lblUsername.ForeColor = System.Drawing.Color.White;
            this.lblUsername.Location = new System.Drawing.Point(40, 220);
            this.lblUsername.AutoSize = true;

            this.txtUsername.Size = new System.Drawing.Size(340, 30);
            this.txtUsername.Location = new System.Drawing.Point(40, 245);
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(30, 38, 54);
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Câmp Parolă (Text sus, casetă jos)
            this.lblPass.Text = "Parolă";
            this.lblPass.ForeColor = System.Drawing.Color.White;
            this.lblPass.Location = new System.Drawing.Point(40, 300);
            this.lblPass.AutoSize = true;

            this.txtPassword.Size = new System.Drawing.Size(340, 30);
            this.txtPassword.Location = new System.Drawing.Point(40, 325);
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(30, 38, 54);
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.UseSystemPasswordChar = true;

            // Buton Ochi (Show Password)
            this.btnShowPass.Text = "👁";
            this.btnShowPass.Location = new System.Drawing.Point(345, 326);
            this.btnShowPass.Size = new System.Drawing.Size(30, 23);
            this.btnShowPass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowPass.FlatAppearance.BorderSize = 0;
            this.btnShowPass.BackColor = System.Drawing.Color.FromArgb(30, 38, 54);
            this.btnShowPass.ForeColor = System.Drawing.Color.White;

            // Buton Login
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Location = new System.Drawing.Point(40, 410);
            this.btnLogin.Size = new System.Drawing.Size(340, 45);
            this.btnLogin.Text = "Conectează-te";
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;

            // Footer cu link către Register
            this.lblNoAccount.Text = "Nu ai un cont?";
            this.lblNoAccount.ForeColor = System.Drawing.Color.Gray;
            this.lblNoAccount.Location = new System.Drawing.Point(110, 480);
            this.lblNoAccount.AutoSize = true;

            this.lnkRegister.Text = "Înregistrează-te";
            this.lnkRegister.LinkColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.lnkRegister.Location = new System.Drawing.Point(205, 480);
            this.lnkRegister.AutoSize = true;

            // Butoane Control (Exact ca în image_62b05d.png)
            SetupControlBtn(btnClose, "✕", 460, System.Drawing.Color.Red);
            SetupControlBtn(btnMaximize, "▢", 420, System.Drawing.Color.DimGray);
            SetupControlBtn(btnMinimize, "—", 380, System.Drawing.Color.DimGray);

            // Adăugare în panel
            pnlContainer.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblBookIcon, lblTitle, lblWelcome, lblSubtitle, lblUsername, txtUsername,
                lblPass, txtPassword, btnShowPass, btnLogin, lblNoAccount, lnkRegister
            });

            // Adăugare în form
            this.Controls.Add(pnlContainer);
            this.Controls.Add(btnClose); this.Controls.Add(btnMaximize); this.Controls.Add(btnMinimize);
            this.pnlContainer.ResumeLayout(false);
            this.pnlContainer.PerformLayout();
            this.ResumeLayout(false);
        }

        private void SetupControlBtn(System.Windows.Forms.Button b, string t, int x, System.Drawing.Color h)
        {
            b.Size = new System.Drawing.Size(40, 30); b.Location = new System.Drawing.Point(x, 0);
            b.FlatStyle = System.Windows.Forms.FlatStyle.Flat; b.FlatAppearance.BorderSize = 0;
            b.Text = t; b.ForeColor = System.Drawing.Color.White; b.FlatAppearance.MouseOverBackColor = h;
            b.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
        }

        private System.Windows.Forms.Panel pnlContainer;
        private System.Windows.Forms.TextBox txtUsername, txtPassword;
        private System.Windows.Forms.Label lblBookIcon, lblTitle, lblWelcome, lblSubtitle, lblUsername, lblPass, lblNoAccount;
        private System.Windows.Forms.LinkLabel lnkRegister;
        private System.Windows.Forms.Button btnLogin, btnShowPass, btnClose, btnMaximize, btnMinimize;
    }
}