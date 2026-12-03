using System;
using System.Drawing;
using System.Windows.Forms;
using OliveBranchBakesGroupProject.Branches.SharonHuntsville;

namespace OliveBranchBakesGroupProject.Branches.SharonHuntsville
{
   
   
    
    public partial class WelcomeForm : Form
    {
        // true when the user leaves with the Back to Console button
        private bool returningToConsole = false;

        public WelcomeForm()
        {
            InitializeComponent();


            // I had to manually add my back button because when I merged my project with the group project
            // I ran into an error that apparently is common when merging .net solutions
            // For some reason, my project worked fine and the designers show up as planned when running the solution
            // but when going to edit the solution file, it comes up as blank. When I went to add a button to the
            // blank designer, the button did not appear and it got rid of all of the picture headers I had.
            // Reference for helping me with hardcoding button: https://stackoverflow.com/questions/47732560/how-can-i-create-a-button-programmatically-in-c-sharp-window-app


            Button btnBackToConsole = new Button();
            btnBackToConsole.Text = "Back to Console";
            btnBackToConsole.Size = new Size(90, 40);
            btnBackToConsole.Location = new Point(20, 240);
            btnBackToConsole.BackColor = Color.FromArgb(199, 74, 122);
            btnBackToConsole.ForeColor = Color.White;
            btnBackToConsole.FlatStyle = FlatStyle.Flat;
            btnBackToConsole.FlatAppearance.BorderSize = 0;
            btnBackToConsole.Click += BtnBackToConsole_Click;
            this.Controls.Add(btnBackToConsole);
            btnBackToConsole.BringToFront();
            this.Text = "Olive Branch Bakes - Huntsville";

        }

        private void BtnBackToConsole_Click(object sender, EventArgs e)
        {
            // go back to the console that is already open instead of making a new one
            returningToConsole = true;
            OliveBranchBakesGroupProject.ConsoleNavigation.ShowConsole();
            this.Close();
        }
        private void btnOrder_Click(object sender, EventArgs e)
        {
            var orderForm = new CustomerOrderForm();
            orderForm.Show();
            this.Hide();
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            var accountForm = new CustomerAccountForm();
            accountForm.Show();
            this.Hide();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            var adminLogin = new AdminLoginForm();
            adminLogin.Show();
            this.Hide();
        }

        private void WelcomeForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // closing with the X ends the app, but Back to Console keeps it running
            if (!returningToConsole)
            {
                Application.Exit();
            }
        }
    }
}
