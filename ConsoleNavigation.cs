using System.Linq;
using System.Windows.Forms;

namespace OliveBranchBakesGroupProject
{
    // Shared by every branch so "Back to Console" works the same way everywhere.
    public static class ConsoleNavigation
    {
        // Shows the admin console that is already open (hidden) instead of making
        // a new one each time, so old consoles do not pile up in the background.
        public static void ShowConsole()
        {
            AdminConsoleForm console = Application.OpenForms.OfType<AdminConsoleForm>().FirstOrDefault();

            if (console == null)
            {
                console = new AdminConsoleForm();
            }

            console.Show();
            console.Activate();
        }
    }
}
