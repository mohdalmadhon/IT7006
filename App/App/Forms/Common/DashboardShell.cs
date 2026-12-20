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
    /// <summary>
    /// Base window for every dashboard: sidebar menu, user card, heading, page area, toasts and keyboard shortcuts.
    /// </summary>
    public class DashboardShell : Form, IDashboard
    {
        private readonly List<PageEntry> pages = new List<PageEntry>();
        private readonly FlowLayoutPanel nav = new FlowLayoutPanel();
        private readonly Panel topBar = new Panel();
        private readonly Label headingLabel = new Label();
        private readonly Label subtitleLabel = new Label();
        private readonly Label chipLabel = new Label();
        private readonly Panel contentHost = new Panel();
        private readonly List<ToastPanel> toasts = new List<ToastPanel>();
        private readonly ToolTip tips = new ToolTip();
        private int currentPage = -1;

        /// <summary>
        /// Raised when the user confirms they want to log out.
        /// </summary>
        public event EventHandler LogoutRequested;

        /// <summary>
        /// Raised when the window must be rebuilt (for example after an appearance change), with the page to reopen.
        /// </summary>
        public event EventHandler<int> RebuildRequested;

        /// <summary>
        /// Creates an empty dashboard (used by the designer).
        /// </summary>
        public DashboardShell()
            : this(null, "User")
        {
        }

        /// <summary>
        /// Creates a dashboard for the given user and role name.
        /// </summary>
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

        /// <summary>
        /// Adds a page to the sidebar menu. The page is created only when it is opened.
        /// </summary>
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
            if (index < 9)
            {
                tips.SetToolTip(button, menuLabel + "  (Ctrl+" + (index + 1) + ")");
            }
            nav.Controls.Add(button);
            pages.Add(new PageEntry
            {
                Heading = heading,
                Subtitle = subtitle,
                CreatePage = createPage,
                Button = button
            });
        }

        /// <summary>
        /// Shows a count badge next to a menu item; zero hides it.
        /// </summary>
        protected void SetBadge(int pageIndex, int count)
        {
            if (pageIndex >= 0 && pageIndex < pages.Count)
            {
                pages[pageIndex].Button.Badge = count;
            }
        }

        /// <summary>
        /// Sets the small chip shown at the top right, such as the current semester.
        /// </summary>
        protected void SetChip(string text)
        {
            chipLabel.Text = text ?? string.Empty;
            chipLabel.Visible = !string.IsNullOrEmpty(chipLabel.Text);
            PositionChip();
        }

        /// <summary>
        /// Opens a page: shows a loading message, creates the page, and shows a friendly error page if it fails.
        /// </summary>
        protected void ShowPage(int index)
        {
            if (index < 0 || index >= pages.Count)
            {
                return;
            }

            PageEntry page = pages[index];
            // Show a loading message straight away so the user sees the page change before its data is loaded.
            Label loading = new Label
            {
                Text = "Loading " + page.Heading + "…",
                Dock = DockStyle.Fill,
                Font = Theme.Mono(9.5f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Background,
                TextAlign = ContentAlignment.MiddleCenter
            };
            contentHost.SuspendLayout();
            // Dispose the old page so its controls and fonts are released.
            foreach (Control old in contentHost.Controls.Cast<Control>().ToList())
            {
                contentHost.Controls.Remove(old);
                old.Dispose();
            }
            contentHost.Controls.Add(loading);
            contentHost.ResumeLayout(true);
            UpdateHeading(page.Heading, page.Subtitle);
            for (int i = 0; i < pages.Count; i++)
            {
                pages[i].Button.Active = i == index;
            }
            currentPage = index;
            if (Visible)
            {
                Refresh();
            }

            Control content;
            Cursor previousCursor = Cursor;
            Cursor = Cursors.WaitCursor;
            try
            {
                // Pages load their data in the constructor; any failure shows an error page instead of closing the app.
                content = page.CreatePage();
            }
            catch (DataAccessException ex)
            {
                ErrorLogger.Log(ex, "Opening " + page.Heading);
                content = new NoticePage("Couldn't load this page", ex.Message, AlertKind.Error);
            }
            // Unexpected errors are logged and shown as a friendly message; out-of-memory errors are left to the global handler.
            catch (Exception ex) when (!(ex is OutOfMemoryException))
            {
                ErrorLogger.Log(ex, "Opening " + page.Heading);
                content = new NoticePage("Something went wrong on this page", ErrorHandler.FriendlyMessage(ex), AlertKind.Error);
            }
            finally
            {
                Cursor = previousCursor;
            }

            content.Dock = DockStyle.Fill;
            contentHost.SuspendLayout();
            contentHost.Controls.Remove(loading);
            loading.Dispose();
            contentHost.Controls.Add(content);
            contentHost.ResumeLayout(true);

            IPageHeading custom = content as IPageHeading;
            string heading = custom != null && !string.IsNullOrEmpty(custom.Heading) ? custom.Heading : page.Heading;
            string subtitle = custom != null && custom.Subtitle != null ? custom.Subtitle : page.Subtitle;
            UpdateHeading(heading, subtitle);
        }

        public int StartPage { get; set; }

        public int CurrentPageIndex
        {
            get { return currentPage; }
        }

        /// <summary>
        /// Opens the page at the given menu position.
        /// </summary>
        public void Navigate(int index)
        {
            BeginInvoke((Action)(() => ShowPage(index)));
        }

        /// <summary>
        /// Asks the application to rebuild this window, for example after the appearance changes.
        /// </summary>
        public void RequestRebuild()
        {
            RebuildRequested?.Invoke(this, Math.Max(0, currentPage));
        }

        /// <summary>
        /// Shows a toast on the dashboard that contains the given control.
        /// </summary>
        public static void ShowToastFrom(Control source, string title, string details, AlertKind kind = AlertKind.Success)
        {
            DashboardShell shell = source == null || source.IsDisposed ? null : source.FindForm() as DashboardShell;
            if (shell != null && !shell.IsDisposed)
            {
                shell.ShowToast(title, details, kind);
            }
        }

        /// <summary>
        /// Shows a toast that slides in at the bottom right and disappears after a few seconds.
        /// </summary>
        public void ShowToast(string title, string details, AlertKind kind)
        {
            ToastPanel toast = new ToastPanel(title, details, kind)
            {
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            int stacked = toasts.Sum(t => t.Height + 12);
            int target = ClientSize.Height - 24 - stacked - toast.Height;
            toast.Location = new Point(ClientSize.Width - 24 - toast.Width, ClientSize.Height);
            Controls.Add(toast);
            toast.BringToFront();
            toasts.Add(toast);
            toast.Click += (sender, e) => RemoveToast(toast);

            Timer slide = new Timer { Interval = 15 };
            slide.Tick += (sender, e) =>
            {
                if (toast.IsDisposed)
                {
                    slide.Stop();
                    slide.Dispose();
                    return;
                }
                int next = toast.Top - Math.Max(3, (toast.Top - target) / 3);
                if (next <= target)
                {
                    next = target;
                    slide.Stop();
                    slide.Dispose();
                }
                toast.Top = next;
            };
            slide.Start();

            Timer life = new Timer { Interval = 3400 };
            life.Tick += (sender, e) =>
            {
                life.Stop();
                life.Dispose();
                RemoveToast(toast);
            };
            life.Start();
        }

        /// <summary>
        /// Handles the keyboard shortcuts: Ctrl+1 to 9, Ctrl+F, Ctrl+comma, Ctrl+Shift+L and F5.
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            Keys key = keyData & Keys.KeyCode;
            Keys modifiers = keyData & Keys.Modifiers;

            if (modifiers == Keys.Control)
            {
                int number = -1;
                if (key >= Keys.D1 && key <= Keys.D9)
                {
                    number = key - Keys.D1;
                }
                else if (key >= Keys.NumPad1 && key <= Keys.NumPad9)
                {
                    number = key - Keys.NumPad1;
                }
                if (number >= 0 && number < pages.Count)
                {
                    Navigate(number);
                    return true;
                }
                if (key == Keys.F && FocusSearch())
                {
                    return true;
                }
                if (key == Keys.Oemcomma && pages.Count > 0)
                {
                    Navigate(pages.Count - 1);
                    return true;
                }
            }
            else if (modifiers == (Keys.Control | Keys.Shift) && key == Keys.L)
            {
                BeginInvoke((Action)(() => LogoutButton_Click(this, EventArgs.Empty)));
                return true;
            }
            else if (keyData == Keys.F5 && currentPage >= 0)
            {
                Navigate(currentPage);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>
        /// Releases the tooltip component.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                tips.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Removes a toast and moves the remaining toasts down.
        /// </summary>
        private void RemoveToast(ToastPanel toast)
        {
            if (!toasts.Remove(toast))
            {
                return;
            }
            Controls.Remove(toast);
            toast.Dispose();
        }

        /// <summary>
        /// Moves the cursor to the search box on the current page. Returns false if there is none.
        /// </summary>
        private bool FocusSearch()
        {
            BrutalTextBox box = FindSearchBox(contentHost);
            if (box == null)
            {
                return false;
            }
            box.Focus();
            box.SelectAll();
            return true;
        }

        /// <summary>
        /// Finds the first visible search box inside a control.
        /// </summary>
        private static BrutalTextBox FindSearchBox(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                BrutalTextBox box = child as BrutalTextBox;
                if (box != null && box.IsSearchBox && box.Visible && box.Enabled)
                {
                    return box;
                }
                BrutalTextBox nested = FindSearchBox(child);
                if (nested != null)
                {
                    return nested;
                }
            }
            return null;
        }

        /// <summary>
        /// Changes the heading and subtitle above the page.
        /// </summary>
        public void UpdateHeading(string heading, string subtitle)
        {
            headingLabel.Text = heading ?? string.Empty;
            subtitleLabel.Text = (subtitle ?? string.Empty).ToUpperInvariant();
            PositionChip();
        }

        /// <summary>
        /// Opens the start page when the window first loads.
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (currentPage < 0 && pages.Count > 0)
            {
                ShowPage(StartPage >= 0 && StartPage < pages.Count ? StartPage : 0);
            }
            PositionChip();
        }

        /// <summary>
        /// Builds the sidebar, header and page area.
        /// </summary>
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

        /// <summary>
        /// Keeps the chip in the top right corner when the window is resized.
        /// </summary>
        private void PositionChip()
        {
            chipLabel.Location = new Point(
                Math.Max(headingLabel.Right + 20, topBar.ClientSize.Width - chipLabel.Width - 28),
                (topBar.ClientSize.Height - chipLabel.Height) / 2);
        }

        /// <summary>
        /// Draws the chip's rounded border.
        /// </summary>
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

        /// <summary>
        /// Asks for confirmation and logs out.
        /// </summary>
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

        /// <summary>
        /// A menu entry: its button, heading text and the function that creates the page.
        /// </summary>
        private class PageEntry
        {
            public string Heading { get; set; }
            public string Subtitle { get; set; }
            public Func<Control> CreatePage { get; set; }
            public NavButton Button { get; set; }
        }

        /// <summary>
        /// The card at the top of the sidebar showing the user's initials, name and role.
        /// </summary>
        private class UserCard : BrutalPanel
        {
            private static readonly Color AvatarColor = ColorTranslator.FromHtml("#FFD86B");
            private readonly string userName;
            private readonly string roleText;
            private readonly string initials;
            private readonly Font nameFont = Theme.Sans(9.75f, FontStyle.Bold);
            private readonly Font roleFont = Theme.Mono(7.5f, FontStyle.Bold);
            private readonly Font initialsFont = Theme.Mono(8.5f, FontStyle.Bold);

            /// <summary>
            /// Creates the user card.
            /// </summary>
            public UserCard(string userName, string roleName)
            {
                this.userName = userName ?? string.Empty;
                roleText = (roleName ?? string.Empty).ToUpperInvariant();
                initials = MakeInitials(this.userName);
                FillColor = Theme.Background;
                BackColor = Theme.Surface;
                ShadowOffset = 3;
            }

            /// <summary>
            /// Releases the fonts used by the card.
            /// </summary>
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

            /// <summary>
            /// Draws the avatar circle, initials, name and role.
            /// </summary>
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
                TextRenderer.DrawText(e.Graphics, initials, initialsFont, avatar, ColorTranslator.FromHtml("#1A1A1A"),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                int textLeft = avatar.Right + 10;
                int textWidth = face.Right - textLeft - 8;
                TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
                TextRenderer.DrawText(e.Graphics, userName, nameFont,
                    new Rectangle(textLeft, face.Y + face.Height / 2 - 19, textWidth, 20), Theme.Main, flags);
                TextRenderer.DrawText(e.Graphics, roleText, roleFont,
                    new Rectangle(textLeft, face.Y + face.Height / 2 + 2, textWidth, 16), Theme.Sub, flags);
            }

            /// <summary>
            /// Returns up to two initials from a name.
            /// </summary>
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
