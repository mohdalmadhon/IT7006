using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using App.Helpers;
using App.Models;
using App.Services;

namespace App.Forms.Common
{
    /// <summary>
    /// Settings page: appearance (theme, accent colour, text size), account details and keyboard shortcuts.
    /// </summary>
    public class SettingsPage : DashboardPage
    {
        private static readonly string[][] Shortcuts =
        {
            new[] { "Ctrl + 1 … 9", "Open a page from the sidebar" },
            new[] { "Ctrl + F", "Jump to the search box" },
            new[] { "F5", "Reload the current page" },
            new[] { "Ctrl + ,", "Open Settings" },
            new[] { "Ctrl + Shift + L", "Log out" },
            new[] { "Enter", "Confirm the open dialog" },
            new[] { "Esc", "Close the open dialog" }
        };

        private readonly User user;
        private readonly AppearanceStore store = new AppearanceStore();
        private readonly AppearanceSettings settings;

        /// <summary>
        /// Builds the settings page for the signed-in user.
        /// </summary>
        public SettingsPage(User user)
        {
            this.user = user;
            settings = (Theme.Current ?? AppearanceSettings.Default).Copy();

            TableLayoutPanel right = new TableLayoutPanel
            {
                BackColor = Theme.Background,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0)
            };
            right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 230f));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            Control account = BuildAccountCard();
            Control shortcuts = BuildShortcutsCard();
            account.Dock = DockStyle.Fill;
            account.Margin = new Padding(0, 0, 0, 18);
            shortcuts.Dock = DockStyle.Fill;
            shortcuts.Margin = new Padding(0);
            right.Controls.Add(account, 0, 0);
            right.Controls.Add(shortcuts, 0, 1);

            AddColumns(56f, BuildAppearanceCard(), right);
        }

        /// <summary>
        /// Builds the appearance card with the theme, accent and text size options.
        /// </summary>
        private Control BuildAppearanceCard()
        {
            Panel body = new Panel { BackColor = Theme.Surface, AutoScroll = true };

            ToggleGroup mode = new ToggleGroup(new[] { "☀  Light", "☾  Dark" });
            mode.Select(settings.Mode == ThemeMode.Dark ? 1 : 0);
            mode.SelectionChanged += (sender, e) =>
            {
                settings.Mode = mode.SelectedIndex == 1 ? ThemeMode.Dark : ThemeMode.Light;
                Save();
            };

            FlowLayoutPanel accents = new FlowLayoutPanel
            {
                BackColor = Theme.Surface,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                Padding = new Padding(0)
            };
            foreach (string name in Theme.AccentNames)
            {
                string accent = name;
                SwatchButton swatch = new SwatchButton(name, Theme.AccentColor(name))
                {
                    Selected = string.Equals(settings.AccentName, name, StringComparison.OrdinalIgnoreCase),
                    Margin = new Padding(0, 0, 10, 0)
                };
                swatch.Click += (sender, e) =>
                {
                    if (!string.Equals(settings.AccentName, accent, StringComparison.OrdinalIgnoreCase))
                    {
                        settings.AccentName = accent;
                        Save();
                    }
                };
                accents.Controls.Add(swatch);
            }

            ToggleGroup size = new ToggleGroup(new[] { "Small", "Normal", "Large" });
            size.Select((int)settings.Size);
            size.SelectionChanged += (sender, e) =>
            {
                settings.Size = (TextSize)size.SelectedIndex;
                Save();
            };

            BrutalButton reset = new BrutalButton
            {
                Text = "RESET TO DEFAULT",
                FillColor = Theme.Surface,
                TextColor = Theme.Main,
                Font = Theme.Mono(8.5f, FontStyle.Bold),
                ShadowOffset = 3,
                BackColor = Theme.Surface,
                Size = new Size(190, 44)
            };
            reset.Click += (sender, e) =>
            {
                AppearanceSettings defaults = AppearanceSettings.Default;
                settings.Mode = defaults.Mode;
                settings.AccentName = defaults.AccentName;
                settings.Size = defaults.Size;
                Save();
            };

            body.Controls.Add(Section("Reset", "Go back to the light theme, blue accent and normal text.", reset, 112));
            body.Controls.Add(Section("Text size", "Makes the text across SCAIS smaller or larger.", size, 112));
            body.Controls.Add(Section("Accent colour", "Used for buttons, highlights, ticks and progress bars.", accents, 136));
            body.Controls.Add(Section("Theme", "Light or dark colours for every screen.", mode, 112));

            CardPanel card = Card("Appearance", body);
            return card;
        }

        /// <summary>
        /// Builds the card with the user's account details.
        /// </summary>
        private Control BuildAccountCard()
        {
            Panel body = new Panel { BackColor = Theme.Surface };
            InfoList info = new InfoList { Dock = DockStyle.Top };
            info.AddRow("Name", user == null ? "-" : user.GetFullName());
            info.AddRow("Email", user == null ? "-" : user.Email);
            info.AddRow("Role", user == null ? "-" : RoleName(user.Type));
            info.AddRow("Signed in until", CurrentSession.IsActive
                ? CurrentSession.ExpiresAtLocal.ToString("ddd d MMM, HH:mm")
                : "-");
            body.Controls.Add(info);
            return Card("Account", body);
        }

        /// <summary>
        /// Builds the card listing the keyboard shortcuts.
        /// </summary>
        private static Control BuildShortcutsCard()
        {
            DataGridView grid = GridStyle.Create("Shortcut", "Action");
            grid.RowTemplate.Height = 40;
            GridStyle.UseMonoFont(grid, 0);
            grid.Columns[0].FillWeight = 70;
            grid.Columns[1].FillWeight = 130;
            foreach (string[] row in Shortcuts)
            {
                grid.Rows.Add(row[0], row[1]);
            }
            grid.DefaultCellStyle.SelectionBackColor = Theme.Surface;
            grid.DefaultCellStyle.SelectionForeColor = Theme.Main;
            grid.ClearSelection();
            return Card("Keyboard shortcuts", grid);
        }

        /// <summary>
        /// Builds one titled section of the appearance card.
        /// </summary>
        private static Panel Section(string title, string description, Control control, int height)
        {
            Panel section = new Panel { Dock = DockStyle.Top, Height = height, BackColor = Theme.Surface };
            Label titleLabel = new Label
            {
                Text = title.ToUpperInvariant(),
                Font = Theme.Mono(8.5f, FontStyle.Bold),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface,
                AutoSize = true,
                Location = new Point(0, 8)
            };
            Label descriptionLabel = new Label
            {
                Text = description,
                Font = Theme.Sans(9.5f),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface,
                AutoSize = true,
                Location = new Point(0, 30)
            };
            control.Location = new Point(0, 56);
            control.BackColor = Theme.Surface;
            section.Controls.Add(titleLabel);
            section.Controls.Add(descriptionLabel);
            section.Controls.Add(control);
            return section;
        }

        /// <summary>
        /// Saves the appearance for this user, applies it and rebuilds the window so every page uses it.
        /// </summary>
        private void Save()
        {
            if (user != null)
            {
                store.Save(user.Id, settings);
            }
            store.Save(Guid.Empty, settings);
            Theme.Apply(settings.Copy());

            DashboardShell shell = Shell;
            if (shell != null)
            {
                shell.BeginInvoke((Action)shell.RequestRebuild);
            }
        }

        /// <summary>
        /// Returns the readable name of a role.
        /// </summary>
        private static string RoleName(UserType type)
        {
            switch (type)
            {
                case UserType.Admin:
                    return "Administrator";
                case UserType.Adviser:
                    return "Adviser";
                default:
                    return "Student";
            }
        }

        /// <summary>
        /// A round colour swatch used to pick the accent colour.
        /// </summary>
        private class SwatchButton : Control
        {
            private readonly Color color;
            private readonly Font font = Theme.Mono(7.5f, FontStyle.Bold);
            private bool selected;
            private bool hovering;

            /// <summary>
            /// Creates a swatch for a named colour.
            /// </summary>
            public SwatchButton(string name, Color color)
            {
                this.color = color;
                Text = name;
                SetStyle(ControlStyles.UserPaint
                    | ControlStyles.AllPaintingInWmPaint
                    | ControlStyles.OptimizedDoubleBuffer
                    | ControlStyles.ResizeRedraw, true);
                BackColor = Theme.Surface;
                Size = new Size(66, 66);
                Cursor = Cursors.Hand;
            }

            public bool Selected
            {
                get { return selected; }
                set { selected = value; Invalidate(); }
            }

            /// <summary>
            /// Highlights the swatch when the mouse is over it.
            /// </summary>
            protected override void OnMouseEnter(EventArgs e)
            {
                hovering = true;
                Invalidate();
                base.OnMouseEnter(e);
            }

            /// <summary>
            /// Removes the highlight when the mouse leaves.
            /// </summary>
            protected override void OnMouseLeave(EventArgs e)
            {
                hovering = false;
                Invalidate();
                base.OnMouseLeave(e);
            }

            /// <summary>
            /// Releases the swatch font.
            /// </summary>
            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    font.Dispose();
                }
                base.Dispose(disposing);
            }

            /// <summary>
            /// Draws the colour circle, its ring and its name.
            /// </summary>
            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.Clear(BackColor);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int size = 38;
                Rectangle circle = new Rectangle((Width - size) / 2, 4, size, size);
                if (selected || hovering)
                {
                    Rectangle ring = circle;
                    ring.Inflate(4, 4);
                    using (Pen pen = new Pen(selected ? Theme.Main : Theme.Sub, Theme.BorderWidth))
                    {
                        g.DrawEllipse(pen, ring);
                    }
                }
                using (SolidBrush brush = new SolidBrush(color))
                {
                    g.FillEllipse(brush, circle);
                }
                using (Pen pen = new Pen(Theme.Main, Theme.BorderWidth))
                {
                    g.DrawEllipse(pen, circle);
                }
                if (selected)
                {
                    TextRenderer.DrawText(g, "✓", font, circle, Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                TextRenderer.DrawText(g, Text.ToUpperInvariant(), font, new Rectangle(0, circle.Bottom + 6, Width, 16),
                    selected ? Theme.Main : Theme.Sub, TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine);
            }
        }
    }
}
