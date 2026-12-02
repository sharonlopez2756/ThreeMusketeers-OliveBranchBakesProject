using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OliveBranchBakesProject.Branches.WyattMontgomery.Forms
{
    public partial class AdminLoginFormV3 : Form
    {
        public AdminLoginFormV3()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            AdminConsoleFormV3 consoleForm = new AdminConsoleFormV3();
            consoleForm.ShowDialog();
        }
    }
}
