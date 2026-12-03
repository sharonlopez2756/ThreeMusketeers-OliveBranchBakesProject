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
    public partial class AdminConsoleForm : Form
    {
        private bool loggingOut = false;

        public AdminConsoleForm()
        {
            InitializeComponent();
        }

        private void btnBranch1_Click(object sender, EventArgs e)
        {
            if (BranchLoginForm.LoginTo(LoginStore.Huntsville, this))
            {
                OpenBranch(new OliveBranchBakesGroupProject.Branches.SharonHuntsville.WelcomeForm());
            }
        }

        private void btnBranch2_Click(object sender, EventArgs e)
        {
            if (BranchLoginForm.LoginTo(LoginStore.Birmingham, this))
            {
                OpenBranch(new OliveBranchBakesGroupProject.Branches.JoaoBirmingham.WelcomeForm());
            }
        }

        private void btnBranch3_Click(object sender, EventArgs e)
        {
            if (BranchLoginForm.LoginTo(LoginStore.Montgomery, this))
            {
                OpenBranch(new OliveBranchBakesProject.Branches.WyattMontgomery.Forms.WelcomeFormV3());
            }
        }

        private void OpenBranch(Form branchForm)
        {
            branchForm.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            loggingOut = true;
            this.Close();
        }

        // closing the console with the X ends the app, even if other forms are still hidden
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            AdminLoginForm login = Application.OpenForms.OfType<AdminLoginForm>().FirstOrDefault();

            if (loggingOut && login != null)
            {
                login.ShowForNewLogin();
            }
            else
            {
                Application.Exit();
            }
        }

        private void AdminConsoleForm_Load(object sender, EventArgs e)
        {

        }
    }
}
