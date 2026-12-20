using System;
using System.Windows.Forms;
using App.Data;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using App.Services;

namespace App
{
    /// <summary>
    /// Controls which window is open: the login form or the dashboard for the signed-in user's role.
    /// </summary>
    public class ScaisContext : ApplicationContext
    {
        private readonly LoginService loginService = new LoginService();
        private readonly AppearanceStore appearance = new AppearanceStore();
        private Form currentForm;

        /// <summary>
        /// Makes sure the database exists, restores a saved session if there is one, and otherwise shows the login form.
        /// </summary>
        public ScaisContext()
        {
            User user = null;
            string noticeTitle = null;
            string noticeDetails = null;
            AlertKind noticeKind = AlertKind.Info;

            try
            {
                // Create or refresh the database first, then try to reopen the session saved on this computer.
                DatabaseInitializer.EnsureDatabase();
                bool expired;
                user = loginService.RestoreSession(out expired);
                if (expired)
                {
                    noticeTitle = "Session expired";
                    noticeDetails = "Your 24-hour session has ended. Please log in again.";
                    noticeKind = AlertKind.Warning;
                }
            }
            // If the database cannot be reached, still show the login screen with an explanation.
            catch (DataAccessException ex)
            {
                ErrorLogger.Log(ex, "Restoring session");
                noticeTitle = ex.Kind == DataErrorKind.ConnectionFailed || ex.Kind == DataErrorKind.Timeout
                    ? "Can't reach the database"
                    : "Couldn't restore your session";
                noticeDetails = ex.Message;
                noticeKind = AlertKind.Error;
            }

            // A valid saved session skips the login screen and opens the user's dashboard.
            if (user != null)
            {
                ShowDashboard(user);
            }
            else
            {
                ShowLogin(noticeTitle, noticeDetails, noticeKind);
            }
        }

        /// <summary>
        /// Opens the login form, optionally with a notice (for example "Your session expired"), using the last appearance settings.
        /// </summary>
        private void ShowLogin(string noticeTitle, string noticeDetails, AlertKind noticeKind)
        {
            Theme.Apply(appearance.Load(Guid.Empty));
            LoginForm login = new LoginForm(loginService);
            if (!string.IsNullOrEmpty(noticeTitle))
            {
                login.ShowNotice(noticeTitle, noticeDetails, noticeKind);
            }
            login.LoggedIn += (sender, user) => ShowDashboard(user);
            SwitchTo(login);
        }

        /// <summary>
        /// Opens the dashboard for the given user on its first page.
        /// </summary>
        private void ShowDashboard(User user)
        {
            ShowDashboard(user, 0, null);
        }

        /// <summary>
        /// Builds the user's dashboard with their saved appearance, opens it on the given page and keeps the previous window's size and position.
        /// </summary>
        private void ShowDashboard(User user, int startPage, Form previous)
        {
            Theme.Apply(appearance.Load(user.Id));
            Form dashboard = user.OpenDashboard();
            IDashboard logoutSource = dashboard as IDashboard;
            if (logoutSource != null)
            {
                logoutSource.LogoutRequested += (sender, e) => LogOut();
            }

            DashboardShell shell = dashboard as DashboardShell;
            if (shell != null)
            {
                shell.StartPage = startPage;
                shell.RebuildRequested += (sender, page) => ShowDashboard(user, page, currentForm);
            }

            if (previous != null && !previous.IsDisposed)
            {
                dashboard.StartPosition = FormStartPosition.Manual;
                dashboard.Bounds = previous.WindowState == FormWindowState.Normal ? previous.Bounds : previous.RestoreBounds;
                if (previous.WindowState == FormWindowState.Maximized)
                {
                    dashboard.WindowState = FormWindowState.Maximized;
                }
            }
            SwitchTo(dashboard);
        }

        /// <summary>
        /// Ends the current session and goes back to the login form.
        /// </summary>
        private void LogOut()
        {
            try
            {
                loginService.Logout();
            }
            catch (DataAccessException ex)
            {
                ErrorLogger.Log(ex, "Logging out");
            }
            ShowLogin("Logged out", "You have been logged out. See you next time.", AlertKind.Info);
        }

        /// <summary>
        /// Shows the next form and closes the current one without ending the application.
        /// </summary>
        private void SwitchTo(Form next)
        {
            Form previous = currentForm;
            currentForm = next;
            next.FormClosed += OnFormClosed;
            next.Show();
            if (previous != null)
            {
                previous.Close();
            }
        }

        /// <summary>
        /// Ends the application when the last open form is closed by the user.
        /// </summary>
        private void OnFormClosed(object sender, FormClosedEventArgs e)
        {
            if (ReferenceEquals(sender, currentForm))
            {
                ExitThread();
            }
        }
    }
}
