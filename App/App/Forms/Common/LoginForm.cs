using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using App.Helpers;
using App.Models;
using App.Services;

namespace App.Forms.Common
{
    public partial class LoginForm : Form
    {
        private const string LoginButtonText = "LOG IN  →";

        private readonly LoginService loginService;
        private bool busy;

        public event EventHandler<User> LoggedIn;

        public LoginForm()
            : this(new LoginService())
        {
        }

        public LoginForm(LoginService loginService)
        {
            InitializeComponent();
            this.loginService = loginService;

            loginButton.Text = LoginButtonText;
            emailBox.TextChanged += (sender, e) => ClearFieldError(emailBox, emailError);
            passwordBox.TextChanged += (sender, e) => ClearFieldError(passwordBox, passwordError);
            formLayout.SizeChanged += (sender, e) => LayoutCard();
            formArea.Resize += (sender, e) => LayoutCard();
            Shown += (sender, e) => emailBox.Focus();

            LayoutCard();
        }

        public void ShowNotice(string title, string details, AlertKind kind)
        {
            alertBox.Kind = kind;
            alertBox.Title = title;
            alertBox.Details = details;
            alertBox.Visible = true;
        }

        private void HideNotice()
        {
            alertBox.Visible = false;
        }

        private async void LoginButton_Click(object sender, EventArgs e)
        {
            if (busy)
            {
                return;
            }

            HideNotice();
            string email = emailBox.Text.Trim();
            string password = passwordBox.Text;
            if (!ValidateInputs(email, password))
            {
                return;
            }

            SetBusy(true);
            try
            {
                User user = await Task.Run(() => loginService.Login(email, password));
                if (user == null)
                {
                    passwordBox.Text = string.Empty;
                    emailBox.State = FieldState.Error;
                    passwordBox.State = FieldState.Error;
                    ShowNotice("Login failed", "Invalid email or password. Please try again.", AlertKind.Error);
                    passwordBox.Focus();
                    return;
                }

                LoggedIn?.Invoke(this, user);
            }
            catch (SqlException)
            {
                ShowNotice("Can't reach the database",
                    "Make sure SQL Server LocalDB is installed and SCAIS.mdf is in the Database folder.",
                    AlertKind.Error);
            }
            catch (ConfigurationErrorsException)
            {
                ShowNotice("Configuration error",
                    "The SCAIS connection string is missing from App.config.",
                    AlertKind.Error);
            }
            catch (Exception ex)
            {
                ShowNotice("Something went wrong", ex.Message, AlertKind.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    SetBusy(false);
                }
            }
        }

        private bool ValidateInputs(string email, string password)
        {
            bool emailValid = true;
            bool passwordValid = true;

            if (InputValidator.IsEmpty(email))
            {
                SetFieldError(emailBox, emailError, "Email is required");
                emailValid = false;
            }
            else if (!InputValidator.IsValidEmail(email))
            {
                SetFieldError(emailBox, emailError, "Enter a valid email, e.g. name@bit.edu.bh");
                emailValid = false;
            }
            else
            {
                emailBox.State = FieldState.Valid;
            }

            if (string.IsNullOrEmpty(password))
            {
                SetFieldError(passwordBox, passwordError, "Password is required");
                passwordValid = false;
            }

            if (!emailValid)
            {
                emailBox.Focus();
            }
            else if (!passwordValid)
            {
                passwordBox.Focus();
            }

            return emailValid && passwordValid;
        }

        private static void SetFieldError(BrutalTextBox box, Label label, string message)
        {
            box.State = FieldState.Error;
            label.Text = "✕ " + message;
            label.Visible = true;
        }

        private static void ClearFieldError(BrutalTextBox box, Label label)
        {
            if (box.State != FieldState.Normal)
            {
                box.State = FieldState.Normal;
            }
            label.Visible = false;
        }

        private void SetBusy(bool value)
        {
            busy = value;
            loginButton.Enabled = !value;
            loginButton.Text = value ? "LOGGING IN..." : LoginButtonText;
            emailBox.Enabled = !value;
            passwordBox.Enabled = !value;
            UseWaitCursor = value;
        }

        private void LayoutCard()
        {
            const int paddingX = 36;
            const int paddingY = 32;
            formLayout.Location = new Point(paddingX, paddingY);
            card.Size = new Size(
                formLayout.Width + paddingX * 2 + card.ShadowOffset,
                formLayout.Height + paddingY * 2 + card.ShadowOffset);
            card.Location = new Point(
                Math.Max(20, (formArea.ClientSize.Width - card.Width) / 2),
                Math.Max(20, (formArea.ClientSize.Height - card.Height) / 2));
        }
    }
}
