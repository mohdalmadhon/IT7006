using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using App.Forms.Common;
using App.Helpers;
using App.Models;

namespace App.Forms.Adviser
{
    // Shows an advisee's full course history in a read-only dialog
    public class HistoryDialog : BrutalDialog
    {
        public HistoryDialog(string studentName, IEnumerable<Enrollment> history)
            : base("Academic history · " + studentName, string.Empty, 980)
        {
            PrimaryAction.Visible = false;
            SecondaryAction.Text = "CLOSE";

            DataGridView grid = RecordGrid.Create();
            grid.Dock = DockStyle.None;
            grid.Bounds = new Rectangle(32, 20, ClientSize.Width - 64, 400);
            GridStyle.ShowWhenEmpty(grid, () => "No courses taken yet");
            RecordGrid.Fill(grid, history);
            Body.Controls.Add(grid);
            BodyHeight = 440;
        }
    }
}
