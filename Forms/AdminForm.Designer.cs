namespace Library.Forms
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.FlowLayoutPanel flowStats;
        private System.Windows.Forms.PictureBox pbAvatar;
        private System.Windows.Forms.Label lblAdminName;
        private System.Windows.Forms.FlowLayoutPanel panelHeaderButtons;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnMaximize;
        private System.Windows.Forms.Button btnMinimize;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelHeaderButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.pbAvatar = new System.Windows.Forms.PictureBox();
            this.lblAdminName = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.flowStats = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();

            // Sidebar - Tema închisă
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(18, 24, 42);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Width = 180;
            // Header - Bara de sus
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 50;

            // Header Buttons container (right side)
            this.panelHeaderButtons.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelHeaderButtons.Width = 140;
            this.panelHeaderButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.panelHeaderButtons.WrapContents = false;
            this.panelHeaderButtons.Padding = new System.Windows.Forms.Padding(8, 10, 8, 8);

            // Minimize button
            this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.Size = new System.Drawing.Size(36, 30);
            this.btnMinimize.Text = "_";
            this.btnMinimize.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnMinimize.BackColor = System.Drawing.Color.White;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);

            // Maximize button
            this.btnMaximize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.Size = new System.Drawing.Size(36, 30);
            this.btnMaximize.Text = "▢";
            this.btnMaximize.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnMaximize.BackColor = System.Drawing.Color.White;
            this.btnMaximize.Click += new System.EventHandler(this.btnMaximize_Click);

            // Close button
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Size = new System.Drawing.Size(36, 30);
            this.btnClose.Text = "X";
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // Add buttons to header container
            this.panelHeaderButtons.Controls.Add(this.btnClose);
            this.panelHeaderButtons.Controls.Add(this.btnMaximize);
            this.panelHeaderButtons.Controls.Add(this.btnMinimize);
            this.panelHeader.Controls.Add(this.panelHeaderButtons);

            // Content - Zona principală
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(244, 247, 252);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;

            // Container Carduri Statistici
            this.flowStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowStats.Height = 160;
            this.flowStats.Padding = new System.Windows.Forms.Padding(20, 25, 0, 0);
            this.panelContent.Controls.Add(this.flowStats);

            // Admin info panel (bottom-left) - contains avatar and labels
            System.Windows.Forms.Panel panelAdminInfo = new System.Windows.Forms.Panel();
            panelAdminInfo.Height = 72;
            panelAdminInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            panelAdminInfo.BackColor = System.Drawing.Color.FromArgb(26, 32, 56);
            panelAdminInfo.Padding = new System.Windows.Forms.Padding(8);

            // Avatar inside admin panel
            this.pbAvatar.Size = new System.Drawing.Size(48, 48);
            this.pbAvatar.Location = new System.Drawing.Point(12, 12);
            this.pbAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbAvatar.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.pbAvatar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.pbAvatar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbAvatar.Click += new System.EventHandler(this.pbAvatar_Click);

            // Name label
            this.lblAdminName.AutoSize = true;
            this.lblAdminName.ForeColor = System.Drawing.Color.White;
            this.lblAdminName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblAdminName.Location = new System.Drawing.Point(72, 14);
            this.lblAdminName.Text = "Ana Popesscu";

            // Role label
            System.Windows.Forms.Label lblAdminRole = new System.Windows.Forms.Label();
            lblAdminRole.AutoSize = true;
            lblAdminRole.ForeColor = System.Drawing.Color.FromArgb(102, 255, 178);
            lblAdminRole.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            lblAdminRole.Location = new System.Drawing.Point(66, 34);
            lblAdminRole.Text = "Admin";

            // Add controls to admin panel and then to sidebar
            panelAdminInfo.Controls.Add(this.pbAvatar);
            panelAdminInfo.Controls.Add(this.lblAdminName);
            panelAdminInfo.Controls.Add(lblAdminRole);
            this.panelSidebar.Controls.Add(panelAdminInfo);

            // Setări Formular
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
        }
    }
}
