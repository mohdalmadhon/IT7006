using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using App.Data;
using App.Helpers;
using App.Models;

namespace App.Forms.Common
{
    public class DashboardShell : Form, IDashboard
    {
        private readonly List<PageEntry> pages = new List<PageEntry>();
        private readonly FlowLayoutPanel nav = new FlowLayoutPanel();
        private readonly Panel topBar = new Panel();
        private readonly Label headingLabel = new Label();
        private readonly Label subtitleLabel = new Label();
        private readonly Label chipLabel = new Label();
        private readonly Panel contentHost = new Panel();
        private int currentPage = -1;

        public event EventHandler LogoutRequested;

        public DashboardShell()
            : this(null, "User")
        {
        }

        public DashboardShell(User user, string roleName)
        {
            CurrentUser = user;
            RoleName = roleName;

            SuspendLayout();
            Text = "SCAIS - " + roleName;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1280, 780);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;
            Font = Theme.Sans(9.75f);
            BuildLayout(user == null ? string.Empty : user.GetFullName(), roleName);
            ResumeLayout(true);
        }

        public User CurrentUser { get; }

        public string RoleName { get; }

        protected void AddPage(string icon, string menuLabel, string heading, string subtitle, Func<Control> createPage)
        {
            int index = pages.Count;
            NavButton button = new NavButton
            {
                IconText = icon,
                Text = menuLabel,
                Width = 206,
                Height = 40,
                Margin = new Padding(0, 0, 0, 4)
            };
            button.Click += (sender, e) => ShowPage(index);
            nav.Controls.Add(button);
            pages.Add(new PageEntry
            {
                Heading = heading,
                Subtitle = subtitle,
                CreatePage = createPage,
                Button = button
            });
        }

        protected void SetBadge(int pageIndex, int count)
        {
            if (pageIndex >= 0 && pageIndex < pages.Count)
            {
                pages[pageIndex].Button.Badge = count;
            }
        }

        protected void SetChip(string text)
        {
            chipLabel.Text = text ?? string.Empty;
            chipLabel.Visible = !string.IsNullOrEmpty(chipLabel.Text);
            PositionChip();
        }

        protected void ShowPage(int index)
        {
            if (index < 0 || index >= pages.Count)
            {
                return;
            }

            PageEntry page = pages[index];
            Control content;
            Cursor previousCursor = Cursor;
            Cursor = Cursors.WaitCursor;
            try
            {
                content = page.CreatePage();
            }
            catch (DataAccessException ex)
            {
                ErrorLogger.Log(ex, "Opening " + page.Heading);
                content = new NoticePage("Couldn't load this page", ex.Message, AlertKind.Error);
            }
            finally
            {
                Cursor = previousCursor;
            }

            content.Dock = DockStyle.Fill;
            contentHost.SuspendLayout();
            foreach (Control old in contentHost.Controls.Cast<Control>().ToList())
            {
                contentHost.Controls.Remove(old);
                old.Dispose();
            }
            contentHost.Controls.Add(content);
            contentHost.ResumeLayout(true);

            IPageHeading custom = content as IPageHeading;
            string heading = custom != null && !string.IsNullOrEmpty(custom.Heading) ? custom.Heading : page.Heading;
            string subtitle = custom != null && custom.Subtitle != null ? custom.Subtitle : page.Subtitle;
            UpdateHeading(heading, subtitle);
            for (int i = 0; i < pages.Count; i++)
            {
                pages[i].Button.Active = i == index;
            }
            currentPage = index;
        }

        public void Navigate(int index)
        {
            BeginInvoke((Action)(() => ShowPage(index)));
        }

        public void UpdateHeading(string heading, string subtitle)
        {
            headingLabel.Text = heading ?? string.Empty;
            subtitleLabel.Text = (subtitle ?? string.Empty).ToUpperInvariant();
            PositionChip();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (currentPage < 0 && pages.Count > 0)
            {
                ShowPage(0);
            }
            PositionChip();
        }

        private void BuildLayout(string userName, string roleName)
        {
            Panel sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 236,
                BackColor = Theme.Surface,
                Padding = new Padding(14, 18, 14, 14)
            };
            Panel sidebarBorder = new Panel { Dock = DockStyle.Left, Width = 2, BackColor = Theme.Main };
            Panel main = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background };

            Label brand = new Label
            {
                Text = "SCAIS",
                Dock = DockStyle.Top,
                Height = 46,
                Font = Theme.Heading(24f),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Label brandSub = new Label
            {
                Text = "BIT COURSE ADVISING",
                Dock = DockStyle.Top,
                Height = 24,
                Font = Theme.Mono(7.5f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface
            };
            Panel brandRule = new Panel { Dock = DockStyle.Top, Height = 2, BackColor = Theme.Main };
            Panel gapAboveCard = new Panel { Dock = DockStyle.Top, Height = 14, BackColor = Theme.Surface };
            UserCard userCard = new UserCard(userName, roleName) { Dock = DockStyle.Top, Height = 68 };
            Panel gapBelowCard = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = Theme.Surface };

            nav.Dock = DockStyle.Fill;
            nav.FlowDirection = FlowDirection.TopDown;
            nav.WrapContents = false;
            nav.BackColor = Theme.Surface;
            nav.Padding = new Padding(0);

            Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = 62, BackColor = Theme.Surface };
            Panel bottomRule = new Panel { Dock = DockStyle.Top, Height = 2, BackColor = Theme.Main };
            NavButton logoutButton = new NavButton
            {
                IconText = "↪",
                Text = "Log Out",
                Location = new Point(0, 16),
                Width = 206,
                Height = 40
            };
            logoutButton.Click += LogoutButton_Click;
            bottom.Controls.Add(logoutButton);
            bottom.Controls.Add(bottomRule);

            sidebar.Controls.Add(nav);
            sidebar.Controls.Add(bottom);
            sidebar.Controls.Add(gapBelowCard);
            sidebar.Controls.Add(userCard);
            sidebar.Controls.Add(gapAboveCard);
            sidebar.Controls.Add(brandRule);
            sidebar.Controls.Add(brandSub);
            sidebar.Controls.Add(brand);

            topBar.Dock = DockStyle.Top;
            topBar.Height = 98;
            topBar.BackColor = Theme.Surface;
            topBar.Resize += (sender, e) => PositionChip();

            headingLabel.AutoSize = true;
            headingLabel.Location = new Point(28, 16);
            headingLabel.Font = Theme.Heading(22f);
            headingLabel.ForeColor = Theme.Main;
            headingLabel.BackColor = Theme.Surface;

            subtitleLabel.AutoSize = true;
            subtitleLabel.Location = new Point(31, 64);
            subtitleLabel.Font = Theme.Mono(8f, FontStyle.Bold);
            subtitleLabel.ForeColor = Theme.Sub;
            subtitleLabel.BackColor = Theme.Surface;

            chipLabel.AutoSize = true;
            chipLabel.Padding = new Padding(12, 7, 12, 7);
            chipLabel.Font = Theme.Mono(8f, FontStyle.Bold);
            chipLabel.ForeColor = Theme.Main;
            chipLabel.BackColor = Theme.Surface;
            chipLabel.Visible = false;
            chipLabel.Paint += ChipLabel_Paint;

            topBar.Controls.Add(chipLabel);
            topBar.Controls.Add(subtitleLabel);
            topBar.Controls.Add(headingLabel);

            Panel topRule = new Panel { Dock = DockStyle.Top, Height = 2, BackColor = Theme.Main };
            contentHost.Dock = DockStyle.Fill;
            contentHost.BackColor = Theme.Background;
            contentHost.Padding = new Padding(28, 24, 28, 24);

            main.Controls.Add(contentHost);
            main.Controls.Add(topRule);
            main.Controls.Add(topBar);

            Controls.Add(main);
            Controls.Add(sidebarBorder);
            Controls.Add(sidebar);
        }

        private void PositionChip()
        {
            chipLabel.Location = new Point(
                Math.Max(headingLabel.Right + 20, topBar.ClientSize.Width - chipLabel.Width - 28),
                (topBar.ClientSize.Height - chipLabel.Height) / 2);
        }

        private void ChipLabel_Paint(object sender, PaintEventArgs e)
        {
            Rectangle bounds = new Rectangle(1, 1, chipLabel.Width - 3, chipLabel.Height - 3);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Theme.RoundedRect(bounds, Math.Min(12, bounds.Height / 2)))
            using (Pen pen = new Pen(Theme.Main, Theme.BorderWidth))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(this,
                "You will be returned to the login screen.",
                "Log out?",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer == DialogResult.Yes)
            {
                LogoutRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        private class PageEntry
        {
            public string Heading { get; set; }
            public string Subtitle { get; set; }
            public Func<Control> CreatePage { get; set; }
            public NavButton Button { get; set; }
        }

        private class UserCard : BrutalPanel
        {
            private static readonly Color AvatarColor = ColorTranslator.FromHtml("#FFD86B");
            private readonly string userName;
            private readonly string roleText;
            private readonly string initials;
            private readonly Font nameFont = Theme.Sans(9.75f, FontStyle.Bold);
            private readonly Font roleFont = Theme.Mono(7.5f, FontStyle.Bold);
            private readonly Font initialsFont = Theme.Mono(8.5f, FontStyle.Bold);

            public UserCard(string userName, string roleName)
            {
                this.userName = userName ?? string.Empty;
                roleText = (roleName ?? string.Empty).ToUpperInvariant();
                initials = MakeInitials(this.userName);
                FillColor = Theme.Background;
                BackColor = Theme.Surface;
                ShadowOffset = 3;
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    nameFont.Dispose();
                    roleFont.Dispose();
                    initialsFont.Dispose();
                }
                base.Dispose(disposing);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Rectangle face = Theme.FaceRect(ClientSize, ShadowOffset);
                Rectangle avatar = new Rectangle(face.X + 10, face.Y + (face.Height - 36) / 2, 36, 36);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush brush = new SolidBrush(AvatarColor))
                {
                    e.Graphics.FillEllipse(brush, avatar);
                }
                using (Pen pen = new Pen(Theme.Main, Theme.BorderWidth))
                {
                    e.Graphics.DrawEllipse(pen, avatar);
                }
                TextRenderer.DrawText(e.Graphics, initials, initialsFont, avatar, Theme.Main,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                int textLeft = avatar.Right + 10;
                int textWidth = face.Right - textLeft - 8;
                TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
                TextRenderer.DrawText(e.Graphics, userName, nameFont,
                    new Rectangle(textLeft, face.Y + face.Height / 2 - 19, textWidth, 20), Theme.Main, flags);
                TextRenderer.DrawText(e.Graphics, roleText, roleFont,
                    new Rectangle(textLeft, face.Y + face.Height / 2 + 2, textWidth, 16), Theme.Sub, flags);
            }

            private static string MakeInitials(string name)
            {
                string[] parts = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string result = string.Empty;
                foreach (string part in parts.Take(2))
                {
                    result += char.ToUpperInvariant(part[0]);
                }
                return result;
            }
        }
    }
}
