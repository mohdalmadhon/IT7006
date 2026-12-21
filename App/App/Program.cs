using System;
using System.Threading;
using System.Windows.Forms;
using App.Helpers;

namespace App
{
    // Entry point of SCAIS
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

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ErrorHandler.Handle(e.Exception, false);
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ErrorHandler.Handle(e.ExceptionObject as Exception, e.IsTerminating);
        }
    }
}
