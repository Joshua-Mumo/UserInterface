using System;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace UserInterface
{
    public partial class LoginForm : Form
    {
        string cs = "Server=localhost;Database=mydb;User ID=appuser;Password=ApostleMichael@8739;";
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (MySqlConnection con = new MySqlConnection(cs))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE Username=@user AND Password=@pass";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@user", txtUser.Text);
                cmd.Parameters.AddWithValue("@pass", txtPass.Text);

                con.Open();
                long result = (long)cmd.ExecuteScalar();
                if (result > 0)
                {

                    // Open Main Form (Dashboard)
                    this.Hide();
                    new DashBoard(txtUser.Text).Show();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password!");
                }
            }
        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            new RegistrationForm().Show();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                // Show password
                txtPass.UseSystemPasswordChar = false;
            }
            else
            {
                // Hide password
                txtPass.UseSystemPasswordChar = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Clear all text fields
            txtUser.Clear();
            txtPass.Clear();

            // Optionally set the focus back to the username box
            txtUser.Focus();
        }
    }
}
