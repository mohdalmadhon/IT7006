using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using App.Data;
using App.Helpers;
using App.Models;
using App.Services;

namespace App.Forms.Common
{
    /// <summary>
    /// The single login screen for all three roles.
    /// </summary>
    public partial class LoginForm : Form
    {
        private const string LoginButtonText = "LOG IN  →";

        private readonly LoginService loginService;
        private bool busy;

        /// <summary>
        /// Raised after a successful login with the signed-in user.
        /// </summary>
        public event EventHandler<User> LoggedIn;

        /// <summary>
        /// Creates the form with the default login service.
        /// </summary>
        public LoginForm()
            : this(new LoginService())
        {
        }

        /// <summary>
        /// Creates the form with the given login service (used by tests and the application context).
        /// </summary>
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

        /// <summary>
        /// Shows a notice above the login fields, such as "Your session expired".
        /// </summary>
        public void ShowNotice(string title, string details, AlertKind kind)
        {
            alertBox.Kind = kind;
            alertBox.Title = title;
            alertBox.Details = details;
            alertBox.Visible = true;
        }

        /// <summary>
        /// Hides the notice.
        /// </summary>
        private void HideNotice()
        {
            alertBox.Visible = false;
        }

        /// <summary>
        /// Validates the fields, logs in on a background thread and opens the dashboard for the user's role.
        /// </summary>
        private async void LoginButton_Click(object sender, EventArgs e)
        {
            if (busy)
            {
                return;
            }

            HideNotice();
            string email = emailBox.Text.Trim();
            string password = passwordBox.Text;
            // Check the fields on screen first, so empty or badly formatted input never reaches the database.
            if (!ValidateInputs(email, password))
            {
                return;
            }

            SetBusy(true);
            try
            {
                // loginService.Login(email, password)); => Log in on a background thread so the window stays responsive while the database is queried.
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

                // The application context opens the dashboard that matches the user's role.
                LoggedIn?.Invoke(this, user);
            }
            catch (DataAccessException ex)
            {
                ErrorLogger.Log(ex, "Login");
                ShowNotice(TitleFor(ex.Kind), ex.Message, AlertKind.Error);
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex, "Login");
                ShowNotice("Something went wrong", ErrorHandler.FriendlyMessage(ex), AlertKind.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    SetBusy(false);
                }
            }
        }

        /// <summary>
        /// Returns the title shown for each kind of database error.
        /// </summary>
        private static string TitleFor(DataErrorKind kind)
        {
            switch (kind)
            {
                case DataErrorKind.ConnectionFailed:
                case DataErrorKind.Timeout:
                    return "Can't reach the database";
                case DataErrorKind.Configuration:
                    return "Configuration error";
                default:
                    return "Login failed";
            }
        }

        /// <summary>
        /// Checks the email and password fields and shows errors under them.
        /// </summary>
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

        /// <summary>
        /// Shows an error under a field.
        /// </summary>
        private static void SetFieldError(BrutalTextBox box, Label label, string message)
        {
            box.State = FieldState.Error;
            label.Text = "✕ " + message;
            label.Visible = true;
        }

        /// <summary>
        /// Removes the error from a field.
        /// </summary>
        private static void ClearFieldError(BrutalTextBox box, Label label)
        {
            if (box.State != FieldState.Normal)
            {
                box.State = FieldState.Normal;
            }
            label.Visible = false;
        }

        /// <summary>
        /// Disables the form and changes the button text while logging in.
        /// </summary>
        private void SetBusy(bool value)
        {
            busy = value;
            loginButton.Enabled = !value;
            loginButton.Text = value ? "LOGGING IN..." : LoginButtonText;
            emailBox.Enabled = !value;
            passwordBox.Enabled = !value;
            UseWaitCursor = value;
        }

        /// <summary>
        /// Centres the login card in the window.
        /// </summary>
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
