using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OliveBranchBakesGroupProject
{
    // (I) Sharon was responsible for creating the group solution file, connecting the project to github, and creating the admin login/console forms
    public partial class AdminLoginForm : Form
    {
        public AdminLoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "oliveadmin" && txtPassword.Text == "oliveadmin123")
            {
                AdminConsoleForm console = new AdminConsoleForm();
                console.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }
        }
    }
}
