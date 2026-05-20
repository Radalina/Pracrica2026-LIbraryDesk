using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Library.Forms
{
    public partial class RegisterForm : Form
    {
        // Definește connString O SINGURĂ DATĂ aici.
        // Am inclus parametrii necesari pentru a evita eroarea de autentificare.
        private string connString = "server=localhost;port=3306;user=root;password=Ra230428;database=libraryapp;AllowPublicKeyRetrieval=True;SslMode=None;";

        public RegisterForm()
        {
            InitializeComponent();
            SetupEvents();
        }

        private void SetupEvents()
        {
            btnClose.Click += (s, e) => Application.Exit();
            btnRegister.Click += BtnRegister_Click;
            lnkLogin.LinkClicked += (s, e) => {
                new LoginForm().Show();
                this.Hide();
            };

            // Funcționalitate pentru afișarea parolei
            btnShowPass.MouseDown += (s, e) => { txtPassword.UseSystemPasswordChar = false; btnShowPass.Text = "🔒"; };
            btnShowPass.MouseUp += (s, e) => { txtPassword.UseSystemPasswordChar = true; btnShowPass.Text = "👁"; };

            this.FormClosing += (s, e) => Application.Exit();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vă rugăm să completați toate câmpurile obligatorii!", "Câmpuri lipsă");
                return;
            }

            string connectionString = "server=localhost;database=libraryapp;uid=root;pwd=Ra230428;AllowPublicKeyRetrieval=True;SslMode=Required;";
            MySqlConnection conn = new MySqlConnection(connectionString);
            {
                try
                {
                    conn.Open();
                    // Interogare SQL pentru tabelul 'users' din baza 'libraryapp'
                    string sql = "INSERT INTO users (FullName, Username, Email, password, Role, IsActive) VALUES (@n, @u, @e, @p, 1, 1)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@n", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Utilizator salvat cu succes în libraryapp!");
                            new LoginForm().Show();
                            this.Hide();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare: " + ex.Message);
                }
            }
        }
    } // Acoladă pentru închiderea clasei
} // Acoladă pentru închiderea namespace-ului