namespace App.Forms.Common
{
    partial class HomeForm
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
            this.topBar = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.logoutButton = new App.Helpers.BrutalButton();
            this.divider = new System.Windows.Forms.Panel();
            this.body = new System.Windows.Forms.Panel();
            this.card = new App.Helpers.BrutalPanel();
            this.cardTitle = new System.Windows.Forms.Label();
            this.cardText = new System.Windows.Forms.Label();
            this.sessionLabel = new System.Windows.Forms.Label();
            this.topBar.SuspendLayout();
            this.body.SuspendLayout();
            this.card.SuspendLayout();
            this.SuspendLayout();
            this.topBar.BackColor = App.Helpers.Theme.Surface;
            this.topBar.Controls.Add(this.logoutButton);
            this.topBar.Controls.Add(this.subtitleLabel);
            this.topBar.Controls.Add(this.titleLabel);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(0, 0);
            this.topBar.Name = "topBar";
            this.topBar.Size = new System.Drawing.Size(1000, 100);
            this.topBar.TabIndex = 0;
            this.titleLabel.AutoSize = true;
            this.titleLabel.BackColor = App.Helpers.Theme.Surface;
            this.titleLabel.Font = App.Helpers.Theme.Heading(22F);
            this.titleLabel.ForeColor = App.Helpers.Theme.Main;
            this.titleLabel.Location = new System.Drawing.Point(30, 16);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(200, 40);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Welcome";
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.BackColor = App.Helpers.Theme.Surface;
            this.subtitleLabel.Font = App.Helpers.Theme.Mono(8.5F, System.Drawing.FontStyle.Bold);
            this.subtitleLabel.ForeColor = App.Helpers.Theme.Sub;
            this.subtitleLabel.Location = new System.Drawing.Point(34, 64);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(200, 16);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "ROLE";
            this.logoutButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.logoutButton.BackColor = App.Helpers.Theme.Surface;
            this.logoutButton.FillColor = App.Helpers.Theme.Danger;
            this.logoutButton.Location = new System.Drawing.Point(834, 26);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Size = new System.Drawing.Size(136, 48);
            this.logoutButton.TabIndex = 2;
            this.logoutButton.Text = "↪  LOG OUT";
            this.logoutButton.Click += new System.EventHandler(this.LogoutButton_Click);
            this.divider.BackColor = App.Helpers.Theme.Main;
            this.divider.Dock = System.Windows.Forms.DockStyle.Top;
            this.divider.Location = new System.Drawing.Point(0, 100);
            this.divider.Name = "divider";
            this.divider.Size = new System.Drawing.Size(1000, 2);
            this.divider.TabIndex = 1;
            this.body.BackColor = App.Helpers.Theme.Background;
            this.body.Controls.Add(this.card);
            this.body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.body.Location = new System.Drawing.Point(0, 102);
            this.body.Name = "body";
            this.body.Size = new System.Drawing.Size(1000, 538);
            this.body.TabIndex = 2;
            this.card.BackColor = App.Helpers.Theme.Background;
            this.card.Controls.Add(this.sessionLabel);
            this.card.Controls.Add(this.cardText);
            this.card.Controls.Add(this.cardTitle);
            this.card.FillColor = App.Helpers.Theme.Surface;
            this.card.Location = new System.Drawing.Point(30, 30);
            this.card.Name = "card";
            this.card.ShadowOffset = 6;
            this.card.Size = new System.Drawing.Size(620, 200);
            this.card.TabIndex = 0;
            this.cardTitle.AutoSize = true;
            this.cardTitle.BackColor = App.Helpers.Theme.Surface;
            this.cardTitle.Font = App.Helpers.Theme.Heading(15F);
            this.cardTitle.ForeColor = App.Helpers.Theme.Main;
            this.cardTitle.Location = new System.Drawing.Point(22, 20);
            this.cardTitle.Name = "cardTitle";
            this.cardTitle.Size = new System.Drawing.Size(300, 28);
            this.cardTitle.TabIndex = 0;
            this.cardTitle.Text = "Your dashboard is on its way";
            this.cardText.BackColor = App.Helpers.Theme.Surface;
            this.cardText.Font = App.Helpers.Theme.Sans(10.5F);
            this.cardText.ForeColor = App.Helpers.Theme.Main;
            this.cardText.Location = new System.Drawing.Point(24, 62);
            this.cardText.Name = "cardText";
            this.cardText.Size = new System.Drawing.Size(560, 56);
            this.cardText.TabIndex = 1;
            this.sessionLabel.AutoSize = true;
            this.sessionLabel.BackColor = App.Helpers.Theme.Surface;
            this.sessionLabel.Font = App.Helpers.Theme.Mono(8.5F, System.Drawing.FontStyle.Bold);
            this.sessionLabel.ForeColor = App.Helpers.Theme.Sub;
            this.sessionLabel.Location = new System.Drawing.Point(24, 140);
            this.sessionLabel.Name = "sessionLabel";
            this.sessionLabel.Size = new System.Drawing.Size(200, 16);
            this.sessionLabel.TabIndex = 2;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = App.Helpers.Theme.Background;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.body);
            this.Controls.Add(this.divider);
            this.Controls.Add(this.topBar);
            this.Font = App.Helpers.Theme.Sans(9.75F);
            this.MinimumSize = new System.Drawing.Size(820, 520);
            this.Name = "HomeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SCAIS";
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            this.body.ResumeLayout(false);
            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel topBar;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private App.Helpers.BrutalButton logoutButton;
        private System.Windows.Forms.Panel divider;
        private System.Windows.Forms.Panel body;
        private App.Helpers.BrutalPanel card;
        private System.Windows.Forms.Label cardTitle;
        private System.Windows.Forms.Label cardText;
        private System.Windows.Forms.Label sessionLabel;
    }
}
