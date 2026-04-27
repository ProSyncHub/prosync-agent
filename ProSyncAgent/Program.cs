using System;
using System.Threading;
using System.Windows.Forms;

namespace ProSyncAgent
{
    internal static class Program
    {
        private static Mutex? _mutex;

        [STAThread]
        static void Main()
        {
            const string mutexName = "ProSyncAgent_SingleInstance_Mutex";
            bool createdNew;

            _mutex = new Mutex(true, mutexName, out createdNew);

            if (!createdNew)
            {
                MessageBox.Show(
                    "ProSync Agent is already running.",
                    "ProSync Agent",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new TrayApplicationContext());

            _mutex.ReleaseMutex();
            _mutex.Dispose();
        }
    }
}