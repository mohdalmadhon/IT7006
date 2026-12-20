using System.Drawing;
using System.Windows.Forms;

namespace App.Helpers
{
    /// <summary>
    /// A panel with a border and hard drop shadow, the base of cards.
    /// </summary>
    public class BrutalPanel : Panel
    {
        private Color fillColor = Theme.Surface;
        private Color borderColor = Theme.Main;
        private int shadowOffset = 6;

        /// <summary>
        /// Creates the panel.
        /// </summary>
        public BrutalPanel()
        {
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Background;
        }

        public Color FillColor
        {
            get { return fillColor; }
            set { fillColor = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; Invalidate(); }
        }

        public int ShadowOffset
        {
            get { return shadowOffset; }
            set { shadowOffset = value; Invalidate(); }
        }

        /// <summary>
        /// Draws the shadow, face and border.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);
            Theme.DrawBox(e.Graphics, Theme.FaceRect(ClientSize, shadowOffset), shadowOffset,
                fillColor, borderColor, borderColor);
            base.OnPaint(e);
        }
    }
}
