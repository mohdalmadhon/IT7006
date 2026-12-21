using System.Windows.Forms;

namespace App.Helpers
{
    // A toolbar row with controls on the left and right
    public class ToolbarPanel : Panel
    {
        private readonly FlowLayoutPanel left = new FlowLayoutPanel();
        private readonly FlowLayoutPanel right = new FlowLayoutPanel();

        public ToolbarPanel()
        {
            BackColor = Theme.Background;
            Height = 64;

            left.Dock = DockStyle.Fill;
            left.WrapContents = false;
            left.FlowDirection = FlowDirection.LeftToRight;
            left.BackColor = Theme.Background;
            left.Padding = new Padding(0);

            right.Dock = DockStyle.Right;
            right.WrapContents = false;
            right.FlowDirection = FlowDirection.RightToLeft;
            right.AutoSize = true;
            right.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            right.BackColor = Theme.Background;
            right.Padding = new Padding(0);

            Controls.Add(left);
            Controls.Add(right);
        }

        public void AddLeft(Control control, int width)
        {
            Prepare(control, width);
            control.Margin = new Padding(0, TopMargin(control), 16, 0);
            left.Controls.Add(control);
        }

        public void AddRight(Control control, int width)
        {
            Prepare(control, width);
            control.Margin = new Padding(14, TopMargin(control), 0, 0);
            right.Controls.Add(control);
        }

        // Sets a control's width and margins
        private static void Prepare(Control control, int width)
        {
            if (width > 0)
            {
                control.Width = width;
            }
            if (control is BrutalTextBox || control is BrutalComboBox)
            {
                control.Height = 52;
            }
            control.BackColor = Theme.Background;

            BrutalTextBox textBox = control as BrutalTextBox;
            if (textBox != null)
            {
                textBox.SurroundColor = Theme.Background;
            }
            BrutalComboBox comboBox = control as BrutalComboBox;
            if (comboBox != null)
            {
                comboBox.SurroundColor = Theme.Background;
            }
        }

        private static int TopMargin(Control control)
        {
            return control.Height >= 52 ? 0 : (52 - control.Height) / 2;
        }
    }
}
