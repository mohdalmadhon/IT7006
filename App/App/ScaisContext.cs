using System;
using System.Windows.Forms;
using App.Data;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using App.Services;

namespace App
{
    // Controls which window is open: the login form or the dashboard for the signed-in user's role
    public class ScaisContext : ApplicationContext
    {
        private readonly LoginService loginService = new LoginService();
        private readonly AppearanceStore appearance = new AppearanceStore();
        private Form currentForm;

        public ScaisContext()
        {
            User user = null;
            string noticeTitle = null;
            string noticeDetails = null;
            AlertKind noticeKind = AlertKind.Info;

            try
            {
                // Create or refresh the database first, then try to reopen the session saved on this computer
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
            // If the database cannot be reached, still show the login screen with an explanation
            catch (DataAccessException ex)
            {
                ErrorLogger.Log(ex, "Restoring session");
                noticeTitle = ex.Kind == DataErrorKind.ConnectionFailed || ex.Kind == DataErrorKind.Timeout
                    ? "Can't reach the database"
                    : "Couldn't restore your session";
                noticeDetails = ex.Message;
                noticeKind = AlertKind.Error;
            }

            // A valid saved session skips the login screen and opens the user's dashboard
            if (user != null)
            {
                ShowDashboard(user);
            }
            else
            {
                ShowLogin(noticeTitle, noticeDetails, noticeKind);
            }
        }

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

        private void ShowDashboard(User user)
        {
            ShowDashboard(user, 0, null);
        }

        // Builds the user's dashboard with their saved appearance, opens it on the given page and keeps the previous window's size and position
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

        private void OnFormClosed(object sender, FormClosedEventArgs e)
        {
            if (ReferenceEquals(sender, currentForm))
            {
                ExitThread();
            }
        }
    }
}
