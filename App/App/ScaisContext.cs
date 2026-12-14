using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using App.Services;

namespace App
{
    public class ScaisContext : ApplicationContext
    {
        private readonly LoginService loginService = new LoginService();
        private Form currentForm;

        public ScaisContext()
        {
            User user = null;
            string noticeTitle = null;
            string noticeDetails = null;
            AlertKind noticeKind = AlertKind.Info;

            try
            {
                bool expired;
                user = loginService.RestoreSession(out expired);
                if (expired)
                {
                    noticeTitle = "Session expired";
                    noticeDetails = "Your 24-hour session has ended. Please log in again.";
                    noticeKind = AlertKind.Warning;
                }
            }
            catch (Exception ex) when (ex is SqlException || ex is ConfigurationErrorsException || ex is InvalidOperationException)
            {
                noticeTitle = "Can't reach the database";
                noticeDetails = "Make sure SQL Server LocalDB is installed and SCAIS.mdf is in the Database folder.";
                noticeKind = AlertKind.Error;
            }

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
            Form dashboard = user.OpenDashboard();
            IDashboard logoutSource = dashboard as IDashboard;
            if (logoutSource != null)
            {
                logoutSource.LogoutRequested += (sender, e) => LogOut();
            }
            SwitchTo(dashboard);
        }

        private void LogOut()
        {
            try
            {
                loginService.Logout();
            }
            catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
            {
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
