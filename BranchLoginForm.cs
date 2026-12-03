using System;
using System.Windows.Forms;
using OliveBranchBakesGroupProject.Logins;

namespace OliveBranchBakesGroupProject
{
    public partial class BranchLoginForm : Form
    {
        private readonly BranchAccount branch;

        public BranchLoginForm(BranchAccount branch)
        {
            InitializeComponent();

            this.branch = branch;
            lblTitle.Text = branch.DisplayName + " Login";
            this.Text = "Olive Branch Bakes - " + branch.DisplayName + " Login";
            lblError.Text = "";
        }

        public static bool LoginTo(string branchName, IWin32Window owner)
        {
            using (BranchLoginForm login = new BranchLoginForm(LoginStore.FindBranch(branchName)))
            {
                return login.ShowDialog(owner) == DialogResult.OK;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";

            if (branch.Matches(txtUsername.Text, txtPassword.Text))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                lblError.Text = "Wrong " + branch.DisplayName + " username or password.";
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
