using System.Drawing;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Common
{
    // A full-page message, used when a page cannot be shown
    public class NoticePage : UserControl
    {
        public NoticePage(string title, string details, AlertKind kind)
        {
            BackColor = Theme.Background;
            AlertBox alert = new AlertBox
            {
                Kind = kind,
                Title = title,
                Details = details,
                BackColor = Theme.Background,
                Location = new Point(0, 0),
                Size = new Size(640, 72),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            Controls.Add(alert);
        }

        public static NoticePage ComingSoon(string page, string stage, string owner)
        {
            return new NoticePage(
                page + " is coming in " + stage,
                "This screen is part of the " + owner + ". The menu item is ready, so the finished page only needs to be plugged in here.",
                AlertKind.Info);
        }
    }
}
