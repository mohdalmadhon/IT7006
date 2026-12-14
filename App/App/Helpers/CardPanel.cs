using System.Windows.Forms;

namespace App.Helpers
{
    public class CardPanel : BrutalPanel
    {
        private readonly Label titleLabel = new Label();

        public CardPanel()
        {
            FillColor = Theme.Surface;
            ShadowOffset = 5;
            Padding = new Padding(18, 12, 18 + 5, 16 + 5);

            titleLabel.Dock = DockStyle.Top;
            titleLabel.Height = 38;
            titleLabel.Font = Theme.Heading(13f);
            titleLabel.ForeColor = Theme.Main;
            titleLabel.BackColor = Theme.Surface;
            titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            Body = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Surface
            };

            Controls.Add(Body);
            Controls.Add(titleLabel);
        }

        public Panel Body { get; }

        public string Title
        {
            get { return titleLabel.Text; }
            set { titleLabel.Text = value; }
        }
    }
}
