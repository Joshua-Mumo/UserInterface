using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserInterface
{
    public partial class DashBoard : Form
    {
        private string currentUser;
        public DashBoard(string username)
        {
            InitializeComponent();
            currentUser = username;
        }
        private void DashBoard_Load(object sender, EventArgs e)
        {
            welcome.Text = $"Welcome, {currentUser}!";
        } private void btnLogout_Click(object sender, EventArgs e)
        {
            // Hide the current MainForm
            this.Hide();

            // Show the LoginForm again
            LoginForm login = new LoginForm();
            login.Show();
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }

        private void welcome_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
