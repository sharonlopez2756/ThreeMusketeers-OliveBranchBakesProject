using System;
using System.Linq;
using System.Windows.Forms;

namespace OliveBranchBakesGroupProject.Branches.JoaoMontgomery
{
    public partial class WelcomeForm : Form
    {
        // true when the user leaves with the Back to Console button
        private bool returningToConsole = false;

        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void btnStartOrder_Click(object sender, EventArgs e)
        {
            CustomerOrderForm orderForm = new CustomerOrderForm();
            this.Hide();
            orderForm.ShowDialog();
            this.Show();
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            AccountForm accountForm = new AccountForm();
            accountForm.ShowDialog();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            FormNavigation.ShowPlannedForm("Administrator Login");
        }

        private void lnkAbout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ProjectInfoForm infoForm = new ProjectInfoForm();
            infoForm.ShowDialog();
        }

        private void lnkMenuData_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MenuDataForm menuForm = new MenuDataForm();
            menuForm.ShowDialog();
        }

        private void btnBackToConsole_Click(object sender, EventArgs e)
        {
            // use the console that is already open (hidden) instead of making another one
            OliveBranchBakesGroupProject.AdminConsoleForm console =
                Application.OpenForms.OfType<OliveBranchBakesGroupProject.AdminConsoleForm>().FirstOrDefault();

            if (console == null)
            {
                console = new OliveBranchBakesGroupProject.AdminConsoleForm();
            }

            returningToConsole = true;
            console.Show();
            this.Close();
        }

        private void WelcomeForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // closing with the X ends the app, because the console is hidden
            if (!returningToConsole)
            {
                Application.Exit();
            }
        }
    }
}
