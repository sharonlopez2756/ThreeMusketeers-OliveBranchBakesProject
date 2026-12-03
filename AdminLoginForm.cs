using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OliveBranchBakesGroupProject.Logins;

namespace OliveBranchBakesGroupProject
{
    // (I) Sharon was responsible for creating the group solution file, connecting the project to github, and creating the admin login/console forms
    public partial class AdminLoginForm : Form
    {
        public AdminLoginForm()
        {
            InitializeComponent();
            if (Errorlabel2 != null)
                Errorlabel2.Text = "";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (Errorlabel2 != null)
                Errorlabel2.Text = "";

            string user = txtUsername2 != null ? (txtUsername2.Text ?? "").Trim() : "";
            string pass = txtPassword2 != null ? (txtPassword2.Text ?? "") : "";

            // the admin login is kept in LoginStore with the branch logins
            if (LoginStore.Admin.Matches(user, pass))
            {
                AdminConsoleForm console = new AdminConsoleForm();
                console.Show();
                this.Hide();
            }
            else
            {
                if (Errorlabel2 != null)
                    Errorlabel2.Text = "Invalid username or password.";
                else
                    MessageBox.Show("Invalid username or password.");

                // clear the wrong password so the user can type it again
                txtPassword2.Clear();
                txtPassword2.Focus();
            }
        }

        // Called on Log Out: clears the old login and shows this form again
        public void ShowForNewLogin()
        {
            txtUsername2.Clear();
            txtPassword2.Clear();
            Errorlabel2.Text = "";
            this.Show();
            this.Activate();
            txtUsername2.Focus();
        }

        // Exit closes the whole app from the login screen
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
