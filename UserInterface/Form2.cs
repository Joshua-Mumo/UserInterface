using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace UserInterface
{
    public partial class RegistrationForm : Form
    {
        string cs = "Server=localhost;Database=mydb;User ID=appuser;Password=ApostleMichael@8739;";
        private object myConnection;
        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            DB db = new DB();
            MySqlCommand cmd = new MySqlCommand(
                "INSERT INTO users (Username, Password, Email) VALUES (@user, @pass, @mail)",
                db.GetConnection());

            cmd.Parameters.AddWithValue("@user", txtUser.Text);
            cmd.Parameters.AddWithValue("@pass", txtPass.Text);
            cmd.Parameters.AddWithValue("@mail", txtEmail.Text);

            db.OpenConnection();

            try
            {
                if (cmd.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Account Created Successfully!");
                }
                else
                {
                    MessageBox.Show("Error while creating account!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            db.CloseConnection();
        }

        private void linkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            new LoginForm().Show();
        }

        private void txtPass_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
