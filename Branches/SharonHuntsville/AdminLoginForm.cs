using System;
using System.Drawing;
using System.Windows.Forms;
using OliveBranchBakesGroupProject.Branches.SharonHuntsville;

namespace OliveBranchBakesGroupProject.Branches.SharonHuntsville
{
    
    public partial class AdminLoginForm : Form
    {
        public AdminLoginForm()
        {
            InitializeComponent();
      
        }

        

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Prototype: open console without real authentication
            var console = new AdminConsoleForm();
            console.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            var welcome = new WelcomeForm();
            welcome.Show();
            this.Close();
        }
    }
}
