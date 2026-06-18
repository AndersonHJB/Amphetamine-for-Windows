using System.Threading;
using Amphetamine.UI;

namespace Amphetamine;

internal static class Program
{
    private static Mutex? _instanceMutex;

    [STAThread]
    private static void Main()
    {
        // Allow only a single running instance.
        _instanceMutex = new Mutex(
            initiallyOwned: true,
            "Amphetamine.SingleInstance.7C0FE1B2-1A3D-4E5F-9A8B-AB12CD34EF56",
            out bool createdNew);

        if (!createdNew)
        {
            MessageBox.Show(
                "Amphetamine 已经在运行（请查看系统托盘）。",
                "Amphetamine", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Application.Run(new TrayApplicationContext());

        GC.KeepAlive(_instanceMutex);
    }
}
