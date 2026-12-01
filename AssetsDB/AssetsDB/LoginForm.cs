using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssetsDB
{
    public partial class LoginForm : Form
    {
        private string connectionString = @"Server=DESKTOP-O8TSIAS\SQLEXPRESS;Database=AssetsDB;Trusted_Connection=True;";
        public LoginForm()
        {
            InitializeComponent();
            Styling();
        }
        private void Styling()
        {
            this.BackColor = Color.FromArgb(32, 34, 37);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "AssetsDB — Авторизация";

            Font modernFont = new Font("Segoe UI", 10, FontStyle.Regular);
            Font titleFont = new Font("Segoe UI", 16, FontStyle.Bold);

            if (this.Controls.ContainsKey("lblTitle"))
            {
                this.Controls["lblTitle"].Font = titleFont;
                this.Controls["lblTitle"].ForeColor = Color.FromArgb(114, 137, 218);
            }

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox)
                {
                    TextBox tb = (TextBox)ctrl; 
                    tb.Font = modernFont;
                    tb.BackColor = Color.FromArgb(47, 49, 54);
                    tb.ForeColor = Color.White;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is Button)
                {
                    Button btn = (Button)ctrl;
                    btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    btn.BackColor = Color.FromArgb(114, 137, 218);
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Cursor = Cursors.Hand;
                }
                else if (ctrl is Label && ctrl.Name != "lblTitle")
                {
                    ctrl.Font = modernFont;
                    ctrl.ForeColor = Color.FromArgb(185, 187, 190);
                }
            }
        }
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string passwordHash = HashPassword(password);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT ID_User, RoleID, FullName FROM Пользователи WHERE Login = @login AND PasswordHash = @hash";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@hash", passwordHash);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string fullName = reader["FullName"].ToString();
                                int role = Convert.ToInt32(reader["RoleID"]);

                                try
                                {
                                    MainForm mainForm = new MainForm(role, fullName);

                                    mainForm.FormClosed += (s, args) => this.Close();

                                    mainForm.Show();
                                    this.Hide();
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("Вторая форма не смогла открыться!\nПричина: " + ex.Message, "Ошибка запуска", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    this.Show(); 
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка подключения: " + ex.Message, "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
