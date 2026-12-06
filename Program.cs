using System;
using System.Threading;
using System.Windows.Forms;
namespace MuseDesktop;

internal static class Program
{
    // Held for the life of the process: its existence is how a second
    // launch knows an instance is already running. MainForm holds the
    // other half (the show-window event below).
    private static Mutex? _singleInstance;

    internal const string ShowWindowEventName = "MuseDesktop.ShowWindow";

    [STAThread]
    private static void Main()
    {
        _singleInstance = new Mutex(true, "MuseDesktop.SingleInstance", out var isFirst);
        if (!isFirst)
        {
            // Already running: ask the first instance to bring its
            // window to the front, then exit without a second UI.
            try
            {
                using var show = EventWaitHandle.OpenExisting(ShowWindowEventName);
                show.Set();
            }
            catch { /* the first instance may not be listening yet */ }
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
        GC.KeepAlive(_singleInstance);
    }
}
