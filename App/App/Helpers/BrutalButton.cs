using System;
using System.Drawing;
using System.Windows.Forms;

namespace App.Helpers
{
    /// <summary>
    /// A flat button with a hard drop shadow that presses down when clicked.
    /// </summary>
    public class BrutalButton : Button
    {
        private Color fillColor = Theme.Accent;
        private Color textColor = Color.White;
        private int shadowOffset = 4;
        private bool hovering;
        private bool pressed;

        /// <summary>
        /// Creates the button.
        /// </summary>
        public BrutalButton()
        {
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Theme.Surface;
            Font = Theme.Mono(10f, FontStyle.Bold);
            Cursor = Cursors.Hand;
            Size = new Size(160, 48);
        }

        public Color FillColor
        {
            get { return fillColor; }
            set { fillColor = value; Invalidate(); }
        }

        public Color TextColor
        {
            get { return textColor; }
            set { textColor = value; Invalidate(); }
        }

        public int ShadowOffset
        {
            get { return shadowOffset; }
            set { shadowOffset = value; Invalidate(); }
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
            pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        /// <summary>
        /// Draws the button pressed down.
        /// </summary>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                pressed = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        /// <summary>
        /// Draws the button released.
        /// </summary>
        protected override void OnMouseUp(MouseEventArgs e)
        {
            pressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        /// <summary>
        /// Redraws the button greyed out or normal.
        /// </summary>
        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        /// <summary>
        /// Draws the shadow, face, border and text.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);

            Rectangle face = Theme.FaceRect(ClientSize, shadowOffset);
            int shadow = shadowOffset;
            if (pressed && Enabled)
            {
                face.Offset(shadowOffset, shadowOffset);
                shadow = 0;
            }

            Color fill = fillColor;
            Color border = Theme.Main;
            Color text = textColor;
            if (!Enabled)
            {
                fill = Theme.Disabled(fillColor);
                border = Theme.Disabled(Theme.Main);
                text = Theme.Blend(textColor, Theme.Surface, 0.3f);
            }
            else if (hovering)
            {
                fill = Theme.Blend(fillColor, Color.Black, 0.08f);
            }

            Theme.DrawBox(g, face, shadow, fill, border, border);
            TextRenderer.DrawText(g, Text, Font, face, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);

            if (Focused && ShowFocusCues)
            {
                Rectangle focus = face;
                focus.Inflate(-5, -5);
                ControlPaint.DrawFocusRectangle(g, focus, text, fill);
            }
        }
    }
}
