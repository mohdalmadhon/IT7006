using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace App.Helpers
{
    /// <summary>
    /// A sidebar menu button with an icon, label and count badge.
    /// </summary>
    public class NavButton : Control
    {
        private readonly Font iconFont = Theme.Sans(11f);
        private readonly Font badgeFont = Theme.Mono(7f, FontStyle.Bold);
        private string iconText = string.Empty;
        private bool active;
        private bool hovering;
        private int badge;

        /// <summary>
        /// Creates the button.
        /// </summary>
        public NavButton()
        {
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw
                | ControlStyles.Selectable, true);
            BackColor = Theme.Surface;
            Font = Theme.Mono(8.75f, FontStyle.Bold);
            Size = new Size(206, 40);
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        public string IconText
        {
            get { return iconText; }
            set { iconText = value ?? string.Empty; Invalidate(); }
        }

        public bool Active
        {
            get { return active; }
            set { active = value; Invalidate(); }
        }

        public int Badge
        {
            get { return badge; }
            set { badge = Math.Max(0, value); Invalidate(); }
        }

        /// <summary>
        /// Releases the button fonts.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                iconFont.Dispose();
                badgeFont.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Shows the hover colour.
        /// </summary>
        protected override void OnMouseEnter(EventArgs e)
        {
            hovering = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        /// <summary>
        /// Removes the hover colour.
        /// </summary>
        protected override void OnMouseLeave(EventArgs e)
        {
            hovering = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        /// <summary>
        /// Opens the page when Enter or Space is pressed.
        /// </summary>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        /// <summary>
        /// Redraws the button when its text changes.
        /// </summary>
        protected override void OnTextChanged(EventArgs e)
        {
            Invalidate();
            base.OnTextChanged(e);
        }

        /// <summary>
        /// Shows the keyboard focus outline.
        /// </summary>
        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        /// <summary>
        /// Removes the keyboard focus outline.
        /// </summary>
        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }

        /// <summary>
        /// Draws the button in its normal, hover or active state.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            Rectangle face = Theme.FaceRect(ClientSize, 3);

            if (active)
            {
                Theme.DrawBox(g, face, 3, Theme.Accent, Theme.Main, Theme.Main);
            }
            else if (hovering || Focused)
            {
                Theme.DrawBox(g, face, 0, Theme.Background, Theme.Main, Theme.Main);
            }

            Color textColor = active ? Color.White : Theme.Main;
            Rectangle iconRect = new Rectangle(face.X + 8, face.Y, 24, face.Height);
            TextRenderer.DrawText(g, iconText, iconFont, iconRect, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            int textRight = badge > 0 ? face.Right - 40 : face.Right - 8;
            Rectangle textRect = new Rectangle(face.X + 38, face.Y, Math.Max(10, textRight - face.X - 38), face.Height);
            TextRenderer.DrawText(g, Text, Font, textRect, textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

            if (badge > 0)
            {
                string label = badge > 99 ? "99+" : badge.ToString();
                Rectangle pill = new Rectangle(face.Right - 34, face.Y + (face.Height - 20) / 2, 26, 20);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = Theme.RoundedRect(pill, 9))
                {
                    using (SolidBrush brush = new SolidBrush(active ? Color.White : Theme.Danger))
                    {
                        g.FillPath(brush, path);
                    }
                    using (Pen pen = new Pen(Theme.Main, Theme.BorderWidth))
                    {
                        g.DrawPath(pen, path);
                    }
                }
                TextRenderer.DrawText(g, label, badgeFont, pill, active ? Theme.Main : Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
