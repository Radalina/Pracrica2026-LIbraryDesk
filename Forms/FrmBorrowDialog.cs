using System;
using System.Drawing;
using System.Windows.Forms;

namespace Library.Forms
{
    public class FrmBorrowDialog : Form
    {
        public string BorrowerName { get; private set; }
        public DateTime DueDate { get; private set; }

        private TextBox txtName;
        private DateTimePicker dtpDue;
        private Button btnOk;

        public FrmBorrowDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.ClientSize = new Size(360, 140);
            this.Text = "Împrumută carte";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            Label l1 = new Label { Text = "Nume cititor", Location = new Point(12, 12), AutoSize = true };
            txtName = new TextBox { Location = new Point(12, 32), Width = 320 };
            Label l2 = new Label { Text = "Scadență", Location = new Point(12, 60), AutoSize = true };
            dtpDue = new DateTimePicker { Location = new Point(12, 80), Width = 200 };

            btnOk = new Button { Text = "Confirmă", Location = new Point(248, 80), Size = new Size(84, 28) };
            btnOk.Click += BtnOk_Click;

            this.Controls.AddRange(new Control[] { l1, txtName, l2, dtpDue, btnOk });
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            BorrowerName = txtName.Text.Trim();
            DueDate = dtpDue.Value.Date;
            if (string.IsNullOrWhiteSpace(BorrowerName))
            {
                MessageBox.Show("Introduceți numele cititorului.", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
