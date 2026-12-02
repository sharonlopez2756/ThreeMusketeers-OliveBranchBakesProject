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
    public partial class AdminConsoleForm : Form
    {
        public AdminConsoleForm()
        {
            InitializeComponent();
        }

        private void btnBranch1_Click(object sender, EventArgs e)
        {
            var branchForm = new OliveBranchBakesGroupProject.Branches.SharonHuntsville.WelcomeForm();
            branchForm.Show();
            this.Hide();
        }

        // Example button logic to follow once the two of you do your button event:
        // var branchForm = new (the name of your solution).(insert the path).whatever your welcomeform is titled();
        //branchForm.Show();
        //this.Hide(); to close the admin console form

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnBranch2_Click(object sender, EventArgs e)
        {
            var branchForm = new OliveBranchBakesGroupProject.Branches.JoaoBirmingham.WelcomeForm();
            branchForm.Show();
            this.Hide();
        }

        private void btnBranch3_Click(object sender, EventArgs e)
        {
            var branchForm = new OliveBranchBakesProject.Branches.WyattMontgomery.Forms.WelcomeFormV3();
            branchForm.Show();
            this.Hide();
        }

        // closing the console with the X ends the app, even if other forms are still hidden
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }

        private void AdminConsoleForm_Load(object sender, EventArgs e)
        {

        }
    }
}
