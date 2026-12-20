using System.Security.Principal;

namespace Printerstellar;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // Sprawdź uprawnienia administratora — instalacja drukarki ich wymaga.
        if (!IsAdministrator())
        {
            MessageBox.Show(
                "Printerstellar requires administrator privileges.\n\n" +
                "Please close this application and run it again as administrator " +
                "(right-click the executable → Run as administrator).",
                "Administrator privileges required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }

    private static bool IsAdministrator()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }
}