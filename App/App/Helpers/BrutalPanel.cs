using System.Drawing;
using System.Windows.Forms;

namespace App.Helpers
{
    // A panel with a border and hard drop shadow, the base of cards
    public class BrutalPanel : Panel
    {
        private Color fillColor = Theme.Surface;
        private Color borderColor = Theme.Main;
        private int shadowOffset = 6;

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

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);
            Theme.DrawBox(e.Graphics, Theme.FaceRect(ClientSize, shadowOffset), shadowOffset,
                fillColor, borderColor, borderColor);
            base.OnPaint(e);
        }
    }
}
