using OliveBranchBakesProject.Branches.WyattMontgomery.Services;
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
    public partial class WelcomeFormV3 : Form
    {
        // true when the user leaves with the Back button
        private bool returningToConsole = false;

        public WelcomeFormV3()
        {
            InitializeComponent();
            this.FormClosed += WelcomeFormV3_FormClosed;
            this.Text = "Olive Branch Bakes - Montgomery";
            Button btnBackToConsole = new Button();
            btnBackToConsole.Text = "Back";
            btnBackToConsole.Size = new Size(90, 40);
            btnBackToConsole.Location = new Point(20, 240);
            btnBackToConsole.BackColor = Color.FromArgb(85, 107, 47);
            btnBackToConsole.ForeColor = Color.White;
            btnBackToConsole.FlatStyle = FlatStyle.Flat;
            btnBackToConsole.FlatAppearance.BorderSize = 0;
            btnBackToConsole.Click += BtnBackToConsole_Click;
            this.Controls.Add(btnBackToConsole);
            btnBackToConsole.BringToFront();

        }
        private void BtnBackToConsole_Click(object sender, EventArgs e)
        {
            // go back to the console that is already open instead of making a new one
            returningToConsole = true;
            OliveBranchBakesGroupProject.ConsoleNavigation.ShowConsole();
            this.Close();
        }

        // The console and admin login are hidden while this branch is open,
        // so closing it with Exit or the X has to end the app.
        // Without this the app kept running with no window on screen.
        private void WelcomeFormV3_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!returningToConsole)
            {
                Application.Exit();
            }
        }
        private void WelcomeForm_Load(object sender, EventArgs e)
        {

        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            CustomerOrderFormV3 orderForm = new CustomerOrderFormV3();
            orderForm.ShowDialog();
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            CustomerAccountFormV3 accountForm = new CustomerAccountFormV3();
            accountForm.ShowDialog();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            AdminLoginFormV3 adminLoginForm = new AdminLoginFormV3();
            adminLoginForm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
