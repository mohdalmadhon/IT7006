namespace App.Forms.Common
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.brandPanel = new System.Windows.Forms.Panel();
            this.brandTitle = new System.Windows.Forms.Label();
            this.brandSubtitle = new System.Windows.Forms.Label();
            this.brandText = new System.Windows.Forms.Label();
            this.brandRoles = new System.Windows.Forms.Label();
            this.brandFooter = new System.Windows.Forms.Label();
            this.divider = new System.Windows.Forms.Panel();
            this.formArea = new System.Windows.Forms.Panel();
            this.card = new App.Helpers.BrutalPanel();
            this.formLayout = new System.Windows.Forms.TableLayoutPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.alertBox = new App.Helpers.AlertBox();
            this.emailLabel = new System.Windows.Forms.Label();
            this.emailBox = new App.Helpers.BrutalTextBox();
            this.emailError = new System.Windows.Forms.Label();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.passwordBox = new App.Helpers.BrutalTextBox();
            this.passwordError = new System.Windows.Forms.Label();
            this.loginButton = new App.Helpers.BrutalButton();
            this.footerLabel = new System.Windows.Forms.Label();
            this.brandPanel.SuspendLayout();
            this.formArea.SuspendLayout();
            this.card.SuspendLayout();
            this.formLayout.SuspendLayout();
            this.SuspendLayout();

            this.brandPanel.BackColor = App.Helpers.Theme.Accent;
            this.brandPanel.Controls.Add(this.brandFooter);
            this.brandPanel.Controls.Add(this.brandRoles);
            this.brandPanel.Controls.Add(this.brandText);
            this.brandPanel.Controls.Add(this.brandSubtitle);
            this.brandPanel.Controls.Add(this.brandTitle);
            this.brandPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.brandPanel.Location = new System.Drawing.Point(0, 0);
            this.brandPanel.Name = "brandPanel";
            this.brandPanel.Size = new System.Drawing.Size(480, 700);
            this.brandPanel.TabIndex = 0;

            this.brandTitle.AutoSize = true;
            this.brandTitle.BackColor = App.Helpers.Theme.Accent;
            this.brandTitle.Font = App.Helpers.Theme.Heading(54F);
            this.brandTitle.ForeColor = System.Drawing.Color.White;
            this.brandTitle.Location = new System.Drawing.Point(52, 130);
            this.brandTitle.Name = "brandTitle";
            this.brandTitle.Size = new System.Drawing.Size(240, 96);
            this.brandTitle.TabIndex = 0;
            this.brandTitle.Text = "SCAIS";

            this.brandSubtitle.AutoSize = true;
            this.brandSubtitle.BackColor = App.Helpers.Theme.Accent;
            this.brandSubtitle.Font = App.Helpers.Theme.Mono(10.5F, System.Drawing.FontStyle.Bold);
            this.brandSubtitle.ForeColor = System.Drawing.Color.White;
            this.brandSubtitle.Location = new System.Drawing.Point(60, 236);
            this.brandSubtitle.Name = "brandSubtitle";
            this.brandSubtitle.Size = new System.Drawing.Size(220, 40);
            this.brandSubtitle.TabIndex = 1;
            this.brandSubtitle.Text = "SMART COURSE ADVISING\r\nINFORMATION SYSTEM";

            this.brandText.BackColor = App.Helpers.Theme.Accent;
            this.brandText.Font = App.Helpers.Theme.Sans(12.5F);
            this.brandText.ForeColor = System.Drawing.Color.White;
            this.brandText.Location = new System.Drawing.Point(58, 300);
            this.brandText.Name = "brandText";
            this.brandText.Size = new System.Drawing.Size(370, 90);
            this.brandText.TabIndex = 2;
            this.brandText.Text = "Plan your semester, check prerequisites automatically and get your adviser\'s approval, all in one place.";

            this.brandRoles.AutoSize = true;
            this.brandRoles.BackColor = App.Helpers.Theme.Accent;
            this.brandRoles.Font = App.Helpers.Theme.Mono(9F, System.Drawing.FontStyle.Bold);
            this.brandRoles.ForeColor = System.Drawing.Color.White;
            this.brandRoles.Location = new System.Drawing.Point(60, 410);
            this.brandRoles.Name = "brandRoles";
            this.brandRoles.Size = new System.Drawing.Size(320, 16);
            this.brandRoles.TabIndex = 3;
            this.brandRoles.Text = "STUDENTS  ·  ADVISERS  ·  ADMINISTRATORS";

            this.brandFooter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.brandFooter.AutoSize = true;
            this.brandFooter.BackColor = App.Helpers.Theme.Accent;
            this.brandFooter.Font = App.Helpers.Theme.Mono(8F, System.Drawing.FontStyle.Bold);
            this.brandFooter.ForeColor = System.Drawing.Color.White;
            this.brandFooter.Location = new System.Drawing.Point(60, 652);
            this.brandFooter.Name = "brandFooter";
            this.brandFooter.Size = new System.Drawing.Size(240, 14);
            this.brandFooter.TabIndex = 4;
            this.brandFooter.Text = "BAHRAIN INSTITUTE OF TECHNOLOGY";

            this.divider.BackColor = App.Helpers.Theme.Main;
            this.divider.Dock = System.Windows.Forms.DockStyle.Left;
            this.divider.Location = new System.Drawing.Point(480, 0);
            this.divider.Name = "divider";
            this.divider.Size = new System.Drawing.Size(2, 700);
            this.divider.TabIndex = 1;

            this.formArea.BackColor = App.Helpers.Theme.Background;
            this.formArea.Controls.Add(this.card);
            this.formArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formArea.Location = new System.Drawing.Point(482, 0);
            this.formArea.Name = "formArea";
            this.formArea.Size = new System.Drawing.Size(638, 700);
            this.formArea.TabIndex = 2;

            this.card.BackColor = App.Helpers.Theme.Background;
            this.card.Controls.Add(this.formLayout);
            this.card.FillColor = App.Helpers.Theme.Surface;
            this.card.Location = new System.Drawing.Point(100, 80);
            this.card.Name = "card";
            this.card.ShadowOffset = 7;
            this.card.Size = new System.Drawing.Size(420, 520);
            this.card.TabIndex = 0;

            this.formLayout.AutoSize = true;
            this.formLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.formLayout.BackColor = App.Helpers.Theme.Surface;
            this.formLayout.ColumnCount = 1;
            this.formLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            this.formLayout.Controls.Add(this.titleLabel, 0, 0);
            this.formLayout.Controls.Add(this.subtitleLabel, 0, 1);
            this.formLayout.Controls.Add(this.alertBox, 0, 2);
            this.formLayout.Controls.Add(this.emailLabel, 0, 3);
            this.formLayout.Controls.Add(this.emailBox, 0, 4);
            this.formLayout.Controls.Add(this.emailError, 0, 5);
            this.formLayout.Controls.Add(this.passwordLabel, 0, 6);
            this.formLayout.Controls.Add(this.passwordBox, 0, 7);
            this.formLayout.Controls.Add(this.passwordError, 0, 8);
            this.formLayout.Controls.Add(this.loginButton, 0, 9);
            this.formLayout.Controls.Add(this.footerLabel, 0, 10);
            this.formLayout.Location = new System.Drawing.Point(36, 32);
            this.formLayout.Margin = new System.Windows.Forms.Padding(0);
            this.formLayout.Name = "formLayout";
            this.formLayout.RowCount = 11;
            this.formLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.formLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.formLayout.Size = new System.Drawing.Size(340, 440);
            this.formLayout.TabIndex = 0;

            this.titleLabel.AutoSize = true;
            this.titleLabel.BackColor = App.Helpers.Theme.Surface;
            this.titleLabel.Font = App.Helpers.Theme.Heading(24F);
            this.titleLabel.ForeColor = App.Helpers.Theme.Main;
            this.titleLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Log in";

            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.BackColor = App.Helpers.Theme.Surface;
            this.subtitleLabel.Font = App.Helpers.Theme.Mono(8.5F);
            this.subtitleLabel.ForeColor = App.Helpers.Theme.Sub;
            this.subtitleLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 22);
            this.subtitleLabel.MaximumSize = new System.Drawing.Size(340, 0);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "One login for every role. You\'ll be sent to your dashboard.";

            this.alertBox.BackColor = App.Helpers.Theme.Surface;
            this.alertBox.Margin = new System.Windows.Forms.Padding(0, 0, 0, 18);
            this.alertBox.Name = "alertBox";
            this.alertBox.Size = new System.Drawing.Size(340, 66);
            this.alertBox.TabIndex = 2;
            this.alertBox.TabStop = false;
            this.alertBox.Visible = false;

            this.emailLabel.AutoSize = true;
            this.emailLabel.BackColor = App.Helpers.Theme.Surface;
            this.emailLabel.Font = App.Helpers.Theme.Mono(8F, System.Drawing.FontStyle.Bold);
            this.emailLabel.ForeColor = App.Helpers.Theme.Sub;
            this.emailLabel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 7);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.TabIndex = 3;
            this.emailLabel.Text = "EMAIL";

            this.emailBox.Margin = new System.Windows.Forms.Padding(0);
            this.emailBox.MaxLength = 100;
            this.emailBox.Name = "emailBox";
            this.emailBox.Placeholder = "name@bit.edu.bh";
            this.emailBox.Size = new System.Drawing.Size(340, 50);
            this.emailBox.SurroundColor = App.Helpers.Theme.Surface;
            this.emailBox.TabIndex = 4;

            this.emailError.AutoSize = true;
            this.emailError.BackColor = App.Helpers.Theme.Surface;
            this.emailError.Font = App.Helpers.Theme.Mono(8F, System.Drawing.FontStyle.Bold);
            this.emailError.ForeColor = App.Helpers.Theme.Error;
            this.emailError.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.emailError.MaximumSize = new System.Drawing.Size(340, 0);
            this.emailError.Name = "emailError";
            this.emailError.TabIndex = 5;
            this.emailError.Visible = false;

            this.passwordLabel.AutoSize = true;
            this.passwordLabel.BackColor = App.Helpers.Theme.Surface;
            this.passwordLabel.Font = App.Helpers.Theme.Mono(8F, System.Drawing.FontStyle.Bold);
            this.passwordLabel.ForeColor = App.Helpers.Theme.Sub;
            this.passwordLabel.Margin = new System.Windows.Forms.Padding(0, 18, 0, 7);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.TabIndex = 6;
            this.passwordLabel.Text = "PASSWORD";

            this.passwordBox.Margin = new System.Windows.Forms.Padding(0);
            this.passwordBox.MaxLength = 128;
            this.passwordBox.Name = "passwordBox";
            this.passwordBox.Placeholder = "Enter your password";
            this.passwordBox.Size = new System.Drawing.Size(340, 50);
            this.passwordBox.SurroundColor = App.Helpers.Theme.Surface;
            this.passwordBox.TabIndex = 7;
            this.passwordBox.UsePasswordChar = true;

            this.passwordError.AutoSize = true;
            this.passwordError.BackColor = App.Helpers.Theme.Surface;
            this.passwordError.Font = App.Helpers.Theme.Mono(8F, System.Drawing.FontStyle.Bold);
            this.passwordError.ForeColor = App.Helpers.Theme.Error;
            this.passwordError.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.passwordError.MaximumSize = new System.Drawing.Size(340, 0);
            this.passwordError.Name = "passwordError";
            this.passwordError.TabIndex = 8;
            this.passwordError.Visible = false;

            this.loginButton.BackColor = App.Helpers.Theme.Surface;
            this.loginButton.Font = App.Helpers.Theme.Mono(11F, System.Drawing.FontStyle.Bold);
            this.loginButton.Margin = new System.Windows.Forms.Padding(0, 26, 0, 0);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(340, 54);
            this.loginButton.TabIndex = 9;
            this.loginButton.Click += new System.EventHandler(this.LoginButton_Click);

            this.footerLabel.BackColor = App.Helpers.Theme.Surface;
            this.footerLabel.Font = App.Helpers.Theme.Mono(8F);
            this.footerLabel.ForeColor = App.Helpers.Theme.Sub;
            this.footerLabel.Margin = new System.Windows.Forms.Padding(0, 18, 0, 0);
            this.footerLabel.Name = "footerLabel";
            this.footerLabel.Size = new System.Drawing.Size(340, 20);
            this.footerLabel.TabIndex = 10;
            this.footerLabel.Text = "Forgot your password? Contact the IT administrator.";
            this.footerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.AcceptButton = this.loginButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = App.Helpers.Theme.Background;
            this.ClientSize = new System.Drawing.Size(1120, 700);
            this.Controls.Add(this.formArea);
            this.Controls.Add(this.divider);
            this.Controls.Add(this.brandPanel);
            this.Font = App.Helpers.Theme.Sans(9.75F);
            this.MinimumSize = new System.Drawing.Size(980, 680);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SCAIS - Log In";
            this.brandPanel.ResumeLayout(false);
            this.brandPanel.PerformLayout();
            this.formArea.ResumeLayout(false);
            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.formLayout.ResumeLayout(false);
            this.formLayout.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel brandPanel;
        private System.Windows.Forms.Label brandTitle;
        private System.Windows.Forms.Label brandSubtitle;
        private System.Windows.Forms.Label brandText;
        private System.Windows.Forms.Label brandRoles;
        private System.Windows.Forms.Label brandFooter;
        private System.Windows.Forms.Panel divider;
        private System.Windows.Forms.Panel formArea;
        private App.Helpers.BrutalPanel card;
        private System.Windows.Forms.TableLayoutPanel formLayout;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private App.Helpers.AlertBox alertBox;
        private System.Windows.Forms.Label emailLabel;
        private App.Helpers.BrutalTextBox emailBox;
        private System.Windows.Forms.Label emailError;
        private System.Windows.Forms.Label passwordLabel;
        private App.Helpers.BrutalTextBox passwordBox;
        private System.Windows.Forms.Label passwordError;
        private App.Helpers.BrutalButton loginButton;
        private System.Windows.Forms.Label footerLabel;
    }
}
