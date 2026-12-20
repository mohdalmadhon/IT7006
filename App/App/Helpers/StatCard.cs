using System.Drawing;
using System.Windows.Forms;

namespace App.Helpers
{
    /// <summary>
    /// A card showing one figure with a caption and note. It can open another page when clicked.
    /// </summary>
    public class StatCard : BrutalPanel
    {
        private readonly Font captionFont = Theme.Mono(8f, FontStyle.Bold);
        private readonly Font valueFont = Theme.Heading(24f);
        private readonly Font noteFont = Theme.Mono(8f);
        private string caption = string.Empty;
        private string valueText = string.Empty;
        private string note = string.Empty;
        private bool clickable;
        private bool hovering;

        /// <summary>
        /// Creates the card.
        /// </summary>
        public StatCard()
        {
            FillColor = Theme.Surface;
            ShadowOffset = 5;
            Size = new Size(220, 124);
        }

        public string Caption
        {
            get { return caption; }
            set { caption = value ?? string.Empty; Invalidate(); }
        }

        public string Value
        {
            get { return valueText; }
            set { valueText = value ?? string.Empty; Invalidate(); }
        }

        public string Note
        {
            get { return note; }
            set { note = value ?? string.Empty; Invalidate(); }
        }

        public bool Clickable
        {
            get { return clickable; }
            set
            {
                clickable = value;
                Cursor = value ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        /// <summary>
        /// Shows the hover colour when the card is clickable.
        /// </summary>
        protected override void OnMouseEnter(System.EventArgs e)
        {
            hovering = true;
            if (clickable)
            {
                FillColor = Theme.Hover;
            }
            base.OnMouseEnter(e);
        }

        /// <summary>
        /// Removes the hover colour.
        /// </summary>
        protected override void OnMouseLeave(System.EventArgs e)
        {
            hovering = false;
            FillColor = Theme.Surface;
            base.OnMouseLeave(e);
        }

        /// <summary>
        /// Releases the card fonts.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                captionFont.Dispose();
                valueFont.Dispose();
                noteFont.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Draws the caption, value, note and the arrow for clickable cards.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Rectangle face = Theme.FaceRect(ClientSize, ShadowOffset);
            int left = face.X + 16;
            int width = face.Width - 32;
            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;

            TextRenderer.DrawText(e.Graphics, caption, captionFont, new Rectangle(left, face.Y + 14, width, 18), Theme.Sub, flags);
            TextRenderer.DrawText(e.Graphics, valueText, valueFont, new Rectangle(left, face.Y + 34, width, 46), Theme.Main, flags | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(e.Graphics, note, noteFont, new Rectangle(left, face.Bottom - 30, width, 18), Theme.Sub, flags);
            if (clickable)
            {
                TextRenderer.DrawText(e.Graphics, "→", captionFont, new Rectangle(face.Right - 34, face.Y + 12, 22, 20),
                    hovering ? Theme.Accent : Theme.Sub, TextFormatFlags.Right | TextFormatFlags.SingleLine);
            }
        }
    }
}
