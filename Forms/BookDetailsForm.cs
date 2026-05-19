using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Library.Models;

namespace Library.Forms
{
    public class BookDetailsForm : Form
    {
        private readonly Book _book;
        private TextBox txtTitle = null!;
        private TextBox txtAuthor = null!;
        private TextBox txtCoverImagePath = null!;
        private PictureBox pbCover = null!;
        private Label lblStatus = null!;
        private Button btnSave = null!;
        private Button btnBorrow = null!;
        private Button btnBrowseCover = null!;

        public BookDetailsForm(Book book)
        {
            _book = book;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            ClientSize = new Size(520, 280);
            Text = "Detalii carte";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            pbCover = new PictureBox
            {
                Location = new Point(12, 14),
                Size = new Size(92, 128),
                BackColor = Color.FromArgb(230, 235, 245),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label l1 = new Label { Text = "Titlu", Location = new Point(122, 12), AutoSize = true };
            txtTitle = new TextBox { Location = new Point(122, 32), Width = 370 };

            Label l2 = new Label { Text = "Autor", Location = new Point(122, 64), AutoSize = true };
            txtAuthor = new TextBox { Location = new Point(122, 84), Width = 370 };

            Label l3 = new Label { Text = "Imagine coperta", Location = new Point(122, 116), AutoSize = true };
            txtCoverImagePath = new TextBox { Location = new Point(122, 136), Width = 280 };
            txtCoverImagePath.TextChanged += (s, e) => LoadCoverPreview();

            btnBrowseCover = new Button { Text = "Alege...", Location = new Point(412, 134), Size = new Size(80, 26) };
            btnBrowseCover.Click += BtnBrowseCover_Click;

            lblStatus = new Label { Location = new Point(12, 176), Size = new Size(480, 24) };

            btnSave = new Button { Text = "Salveaza", Location = new Point(320, 224), Size = new Size(80, 28) };
            btnSave.Click += BtnSave_Click;

            btnBorrow = new Button { Text = "Imprumuta", Location = new Point(412, 224), Size = new Size(80, 28) };
            btnBorrow.Click += BtnBorrow_Click;

            Controls.AddRange(new Control[] { pbCover, l1, txtTitle, l2, txtAuthor, l3, txtCoverImagePath, btnBrowseCover, lblStatus, btnSave, btnBorrow });
        }

        private void LoadData()
        {
            txtTitle.Text = _book.Title;
            txtAuthor.Text = _book.Author;
            txtCoverImagePath.Text = _book.CoverImagePath;
            LoadCoverPreview();
            UpdateStatus();
        }

        private void BtnBrowseCover_Click(object? sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Alege imaginea de coperta";
                dialog.Filter = "Imagini|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Toate fisierele|*.*";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    txtCoverImagePath.Text = dialog.FileName;
                }
            }
        }

        private void LoadCoverPreview()
        {
            pbCover.Image?.Dispose();
            pbCover.Image = null;

            var path = txtCoverImagePath.Text.Trim();
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return;
            }

            try
            {
                using (var image = Image.FromFile(path))
                {
                    pbCover.Image = new Bitmap(image);
                }
            }
            catch
            {
                pbCover.Image = null;
            }
        }

        private void UpdateStatus()
        {
            if (_book.IsBorrowed)
            {
                lblStatus.Text = $"Imprumutata de {_book.BorrowedBy}, scadenta {_book.DueDate:dd MMM yyyy}";
                btnBorrow.Text = "Returneaza";
            }
            else
            {
                lblStatus.Text = "Disponibila";
                btnBorrow.Text = "Imprumuta";
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            _book.Title = txtTitle.Text.Trim();
            _book.Author = txtAuthor.Text.Trim();
            _book.CoverImagePath = txtCoverImagePath.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnBorrow_Click(object? sender, EventArgs e)
        {
            if (_book.IsBorrowed)
            {
                _book.IsBorrowed = false;
                _book.BorrowedBy = null;
                _book.DueDate = null;
            }
            else
            {
                using (var f = new FrmBorrowDialog())
                {
                    if (f.ShowDialog() == DialogResult.OK)
                    {
                        _book.IsBorrowed = true;
                        _book.BorrowedBy = f.BorrowerName;
                        _book.DueDate = f.DueDate;
                    }
                }
            }

            UpdateStatus();
            DialogResult = DialogResult.OK;
        }
    }
}
