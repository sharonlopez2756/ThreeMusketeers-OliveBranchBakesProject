using System.Linq;
using System.Windows.Forms;

namespace OliveBranchBakesGroupProject
{
    public static class ConsoleNavigation
    {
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
