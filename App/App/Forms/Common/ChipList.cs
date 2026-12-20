using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Common
{
    /// <summary>
    /// A row of small labels ("chips") that wraps onto new lines.
    /// </summary>
    public class ChipList : FlowLayoutPanel
    {
        private string emptyText = "No courses selected yet";

        /// <summary>
        /// Creates an empty chip list.
        /// </summary>
        public ChipList()
        {
            BackColor = Theme.Surface;
            WrapContents = true;
            FlowDirection = FlowDirection.LeftToRight;
            Padding = new Padding(0);
            Height = 48;
        }

        public string EmptyText
        {
            get { return emptyText; }
            set { emptyText = value ?? string.Empty; }
        }

        /// <summary>
        /// Replaces the chips with the given texts.
        /// </summary>
        public void SetChips(IEnumerable<string> chips)
        {
            SuspendLayout();
            while (Controls.Count > 0)
            {
                Control old = Controls[0];
                Controls.RemoveAt(0);
                old.Dispose();
            }

            foreach (string chip in chips)
            {
                Controls.Add(MakeChip(chip, true));
            }
            if (Controls.Count == 0)
            {
                Controls.Add(MakeChip(emptyText, false));
            }
            ResumeLayout(true);
            int bottom = 0;
            foreach (Control control in Controls)
            {
                bottom = System.Math.Max(bottom, control.Bottom + control.Margin.Bottom);
            }
            Height = System.Math.Max(48, bottom + 4);
        }

        /// <summary>
        /// Creates one chip label.
        /// </summary>
        private static Control MakeChip(string text, bool boxed)
        {
            Font font = Theme.Mono(8.5f, FontStyle.Bold);
            Size size = TextRenderer.MeasureText(text, font);
            if (!boxed)
            {
                return new Label
                {
                    Text = text,
                    Font = Theme.Mono(8.5f),
                    ForeColor = Theme.Sub,
                    BackColor = Theme.Surface,
                    AutoSize = true,
                    Margin = new Padding(0, 10, 0, 0)
                };
            }
            BrutalPanel chip = new BrutalPanel
            {
                FillColor = Theme.Surface,
                ShadowOffset = 3,
                BackColor = Theme.Surface,
                Size = new Size(size.Width + 24, 38),
                Margin = new Padding(0, 0, 10, 8)
            };
            chip.Controls.Add(new Label
            {
                Text = text,
                Font = font,
                ForeColor = Theme.Main,
                BackColor = Theme.Surface,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(3, 3, size.Width + 14, 28)
            });
            return chip;
        }
    }
}
