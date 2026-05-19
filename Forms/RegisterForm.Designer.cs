namespace Library.Forms
{
    partial class RegisterForm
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
            this.lblCreateAccount = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnShowPass = new System.Windows.Forms.Button();
            this.lblConfirmPass = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lblHaveAccount = new System.Windows.Forms.Label();
            this.lnkLogin = new System.Windows.Forms.LinkLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.pnlContainer.SuspendLayout();
            this.SuspendLayout();

            // Form
            this.BackColor = System.Drawing.Color.FromArgb(15, 20, 30);
            this.ClientSize = new System.Drawing.Size(500, 800);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // Container
            this.pnlContainer.BackColor = System.Drawing.Color.FromArgb(24, 30, 42);
            this.pnlContainer.Location = new System.Drawing.Point(40, 50);
            this.pnlContainer.Size = new System.Drawing.Size(420, 710);

            // Header - LibraryDesk & Imaginea image_ef295c.png
            this.lblBookIcon.Text = "📖";
            this.lblBookIcon.Font = new System.Drawing.Font("Segoe UI", 35F);
            this.lblBookIcon.ForeColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.lblBookIcon.Size = new System.Drawing.Size(420, 60);
            this.lblBookIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBookIcon.Location = new System.Drawing.Point(0, 20);

            this.lblTitle.Text = "LibraryDesk";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.lblTitle.Size = new System.Drawing.Size(420, 45);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Location = new System.Drawing.Point(0, 80);

            // Elementele din imaginea image_ef295c.png
            this.lblCreateAccount.Text = "Creează un cont nou";
            this.lblCreateAccount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCreateAccount.ForeColor = System.Drawing.Color.White;
            this.lblCreateAccount.Size = new System.Drawing.Size(420, 30);
            this.lblCreateAccount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCreateAccount.Location = new System.Drawing.Point(0, 130);

            this.lblSubtitle.Text = "Completează formularul pentru a te înregistra";
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Size = new System.Drawing.Size(420, 20);
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSubtitle.Location = new System.Drawing.Point(0, 160);

            // Input Fields
            ConfigureLabel(lblFullName, "Nume complet", 200);
            ConfigureTextBox(txtFullName, 225, 340);

            ConfigureLabel(lblEmail, "Email", 280);
            ConfigureTextBox(txtEmail, 305, 165);

            ConfigureLabel(lblUsername, "Utilizator", 280, 215);
            txtUsername.Location = new System.Drawing.Point(215, 305);
            ConfigureTextBox(txtUsername, 305, 165);

            ConfigureLabel(lblPass, "Parolă", 360);
            ConfigureTextBox(txtPassword, 385, 340, true);

            this.btnShowPass.Text = "👁";
            this.btnShowPass.Location = new System.Drawing.Point(345, 386);
            this.btnShowPass.Size = new System.Drawing.Size(30, 23);
            this.btnShowPass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowPass.FlatAppearance.BorderSize = 0;
            this.btnShowPass.BackColor = System.Drawing.Color.FromArgb(30, 38, 54);
            this.btnShowPass.ForeColor = System.Drawing.Color.White;

            ConfigureLabel(lblConfirmPass, "Confirmă Parola", 440);
            ConfigureTextBox(txtConfirmPassword, 465, 340, true);

            // Buton Register
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnRegister.Location = new System.Drawing.Point(40, 550);
            this.btnRegister.Size = new System.Drawing.Size(340, 45);
            this.btnRegister.Text = "Înregistrează-te";

            // Link către Login
            this.lblHaveAccount.Text = "Ai deja un cont?";
            this.lblHaveAccount.ForeColor = System.Drawing.Color.Gray;
            this.lblHaveAccount.Location = new System.Drawing.Point(100, 620);
            this.lblHaveAccount.AutoSize = true;

            this.lnkLogin.Text = "Conectează-te";
            this.lnkLogin.LinkColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.lnkLogin.Location = new System.Drawing.Point(210, 620);
            this.lnkLogin.AutoSize = true;

            // Window Controls
            SetupControlBtn(btnClose, "✕", 460, System.Drawing.Color.Red);
            SetupControlBtn(btnMaximize, "▢", 420, System.Drawing.Color.Gray);
            SetupControlBtn(btnMinimize, "—", 380, System.Drawing.Color.Gray);

            pnlContainer.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblBookIcon, lblTitle, lblCreateAccount, lblSubtitle, lblFullName, txtFullName,
                lblEmail, txtEmail, lblUsername, txtUsername, lblPass, txtPassword,
                btnShowPass, lblConfirmPass, txtConfirmPassword, btnRegister, lblHaveAccount, lnkLogin
            });

            this.Controls.Add(pnlContainer);
            this.Controls.Add(btnClose); this.Controls.Add(btnMaximize); this.Controls.Add(btnMinimize);
            this.pnlContainer.ResumeLayout(false);
            this.pnlContainer.PerformLayout();
            this.ResumeLayout(false);
        }

        private void ConfigureLabel(System.Windows.Forms.Label l, string t, int y, int x = 40)
        {
            l.Text = t; l.ForeColor = System.Drawing.Color.White; l.Location = new System.Drawing.Point(x, y); l.AutoSize = true;
        }

        private void ConfigureTextBox(System.Windows.Forms.TextBox t, int y, int w, bool pass = false)
        {
            t.Size = new System.Drawing.Size(w, 30); t.Location = new System.Drawing.Point(t.Location.X == 0 ? 40 : t.Location.X, y);
            t.BackColor = System.Drawing.Color.FromArgb(30, 38, 54); t.ForeColor = System.Drawing.Color.White;
            t.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            if (pass) t.UseSystemPasswordChar = true;
        }

        private void SetupControlBtn(System.Windows.Forms.Button b, string t, int x, System.Drawing.Color h)
        {
            b.Size = new System.Drawing.Size(40, 30); b.Location = new System.Drawing.Point(x, 0);
            b.FlatStyle = System.Windows.Forms.FlatStyle.Flat; b.FlatAppearance.BorderSize = 0;
            b.Text = t; b.ForeColor = System.Drawing.Color.White; b.FlatAppearance.MouseOverBackColor = h;
        }

        private System.Windows.Forms.Panel pnlContainer;
        private System.Windows.Forms.TextBox txtFullName, txtEmail, txtUsername, txtPassword, txtConfirmPassword;
        private System.Windows.Forms.Label lblBookIcon, lblTitle, lblCreateAccount, lblSubtitle, lblFullName, lblEmail, lblUsername, lblPass, lblConfirmPass, lblHaveAccount;
        private System.Windows.Forms.LinkLabel lnkLogin;
        private System.Windows.Forms.Button btnRegister, btnShowPass, btnClose, btnMaximize, btnMinimize;
    }
}