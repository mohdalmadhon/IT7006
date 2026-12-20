using System;
using System.Threading;
using System.Windows.Forms;
using App.Helpers;

namespace App
{
    /// <summary>
    /// Entry point of SCAIS. Sets up global error handling and starts the application context.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            Application.Run(new ScaisContext());
        }

        /// <summary>
        /// Handles exceptions thrown on the UI thread so the app can show a friendly message instead of crashing.
        /// </summary>
        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ErrorHandler.Handle(e.Exception, false);
        }

        /// <summary>
        /// Handles exceptions thrown on background threads; these are logged and treated as fatal.
        /// </summary>
        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ErrorHandler.Handle(e.ExceptionObject as Exception, e.IsTerminating);
        }
    }
}
