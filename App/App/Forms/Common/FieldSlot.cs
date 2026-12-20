using System.Drawing;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Common
{
    /// <summary>
    /// A labelled input with room for an error message under it.
    /// </summary>
    public class FieldSlot : Panel
    {
        public const int SlotHeight = 112;

        private readonly Label captionLabel = new Label();
        private readonly Label messageLabel = new Label();
        private string hint = string.Empty;

        /// <summary>
        /// Creates a slot with a caption above the input.
        /// </summary>
        public FieldSlot(string caption, Control input)
        {
            Input = input;
            BackColor = Theme.Surface;
            Margin = new Padding(0, 0, 18, 0);

            captionLabel.Dock = DockStyle.Top;
            captionLabel.Height = 24;
            captionLabel.Font = Theme.Mono(8f, FontStyle.Bold);
            captionLabel.ForeColor = Theme.Sub;
            captionLabel.BackColor = Theme.Surface;
            captionLabel.TextAlign = ContentAlignment.BottomLeft;
            captionLabel.Text = (caption ?? string.Empty).ToUpperInvariant();

            input.Dock = DockStyle.Top;
            input.Height = 52;

            messageLabel.Dock = DockStyle.Fill;
            messageLabel.Font = Theme.Mono(8f, FontStyle.Bold);
            messageLabel.ForeColor = Theme.Sub;
            messageLabel.BackColor = Theme.Surface;
            messageLabel.Padding = new Padding(0, 4, 0, 0);

            Controls.Add(messageLabel);
            Controls.Add(input);
            Controls.Add(captionLabel);

            BrutalTextBox textBox = input as BrutalTextBox;
            if (textBox != null)
            {
                textBox.TextChanged += (sender, e) => ClearError();
            }
            BrutalComboBox comboBox = input as BrutalComboBox;
            if (comboBox != null)
            {
                comboBox.SelectedIndexChanged += (sender, e) => ClearError();
            }
        }

        public Control Input { get; }

        public bool HasError { get; private set; }

        public string Caption
        {
            get { return captionLabel.Text; }
            set { captionLabel.Text = (value ?? string.Empty).ToUpperInvariant(); }
        }

        public string Hint
        {
            get { return hint; }
            set
            {
                hint = value ?? string.Empty;
                if (!HasError)
                {
                    messageLabel.Text = hint;
                }
            }
        }

        /// <summary>
        /// Shows an error message and a red border.
        /// </summary>
        public void ShowError(string message)
        {
            HasError = true;
            messageLabel.ForeColor = Theme.Error;
            messageLabel.Text = "✕ " + message;
            SetState(FieldState.Error);
        }

        /// <summary>
        /// Shows a green border to mark the value as valid.
        /// </summary>
        public void ShowValid()
        {
            ClearError();
            SetState(FieldState.Valid);
        }

        /// <summary>
        /// Removes any error or valid marking.
        /// </summary>
        public void ClearError()
        {
            if (HasError)
            {
                SetState(FieldState.Normal);
            }
            HasError = false;
            messageLabel.ForeColor = Theme.Sub;
            messageLabel.Text = hint;
        }

        /// <summary>
        /// Applies the border state to the input.
        /// </summary>
        private void SetState(FieldState state)
        {
            BrutalTextBox textBox = Input as BrutalTextBox;
            if (textBox != null)
            {
                textBox.State = state;
            }
            BrutalComboBox comboBox = Input as BrutalComboBox;
            if (comboBox != null)
            {
                comboBox.State = state;
            }
        }
    }
}
