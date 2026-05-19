using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Library.Data; // Asigură-te că namespace-ul corespunde cu DbConnection.cs
using Library.Models;

namespace Library.Forms
{
    public partial class LoginForm : Form
    {
        // Folosim clasa centralizată pentru a menține string-ul de conexiune curat
        private DbConnection db = new DbConnection();

        public LoginForm()
        {
            InitializeComponent();

            // 1. Control Fereastră
            btnClose.Click += (s, e) => Application.Exit();
            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            btnMaximize.Click += (s, e) => {
                this.WindowState = (this.WindowState == FormWindowState.Maximized)
                    ? FormWindowState.Normal : FormWindowState.Maximized;
            };

            // 2. Control Vizibilitate Parolă
            txtPassword.UseSystemPasswordChar = true;
            btnShowPass.MouseDown += (s, e) => { txtPassword.UseSystemPasswordChar = false; };
            btnShowPass.MouseUp += (s, e) => { txtPassword.UseSystemPasswordChar = true; };

            // 3. Redirecționare către Register
            lnkRegister.LinkClicked += (s, e) => {
                RegisterForm reg = new RegisterForm();
                reg.Show();
                this.Hide();
            };

            // 4. Logica de Conectare INTEGRATĂ CU BAZA DE DATE
            btnLogin.Click += BtnLogin_Click;

            this.FormClosing += (s, e) => Application.Exit();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            // Validare rapidă câmpuri goale
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Vă rugăm să introduceți utilizatorul și parola!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    // Modificat conform imaginii image_558c78.png: coloana reală este 'Username'
                    string sql = "SELECT FullName, Username, Email, Role FROM users WHERE Username = @u AND password = @p";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPassword.Text.Trim());

                    using MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int role = Convert.ToInt32(reader["Role"]);
                        User currentUser = new User
                        {
                            FullName = reader["FullName"]?.ToString() ?? txtUsername.Text.Trim(),
                            Username = reader["Username"]?.ToString() ?? txtUsername.Text.Trim(),
                            Email = reader["Email"]?.ToString() ?? string.Empty,
                            Role = role == 0 ? "Admin" : "User"
                        };

                        MessageBox.Show("Autentificare reușită!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Redirecționare logică în funcție de rol
                        if (role == 0) // Admin
                        {
                            AdminForm adminDash = new AdminForm();
                            adminDash.Show();
                        }
                        else // User normal (Role = 1)
                        {
                            UserForm userDash = new UserForm(currentUser);
                            userDash.Show();
                        }

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Date incorecte! Verificați utilizatorul și parola.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare tehnică de conexiune: " + ex.Message, "Eroare SQL", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
        }

        // Permite mutarea ferestrei
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
    }
}
