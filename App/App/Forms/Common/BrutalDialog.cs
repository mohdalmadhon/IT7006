using System;
using System.Drawing;
using System.Windows.Forms;
using App.Data;
using App.Helpers;

namespace App.Forms.Common
{
    /// <summary>
    /// Base dialog with the SCAIS look: a title, a grid of fields and primary and secondary buttons.
    /// </summary>
    public class BrutalDialog : Form
    {
        private const int HeaderHeight = 86;
        private const int FooterHeight = 90;
        private const int FieldsPadding = 32;

        private readonly Label titleLabel = new Label();
        private TableLayoutPanel fields;
        private Control firstInput;
        private int fieldRows;

        /// <summary>
        /// Creates an empty dialog (used by the designer).
        /// </summary>
        public BrutalDialog()
            : this("SCAIS", "SAVE", 760)
        {
        }

        /// <summary>
        /// Creates a dialog with a title, primary button text and width.
        /// </summary>
        public BrutalDialog(string title, string primaryText, int width)
        {
            SuspendLayout();
            Text = "SCAIS - " + title;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Surface;
            Font = Theme.Sans(9.75f);
            ClientSize = new Size(width, HeaderHeight + FooterHeight + 200);

            Panel header = new Panel { Dock = DockStyle.Top, Height = HeaderHeight - 2, BackColor = Theme.Surface };
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(FieldsPadding, 24);
            titleLabel.Font = Theme.Heading(18f);
            titleLabel.ForeColor = Theme.Main;
            titleLabel.BackColor = Theme.Surface;
            titleLabel.Text = title;
            header.Controls.Add(titleLabel);
            Panel headerRule = new Panel { Dock = DockStyle.Top, Height = 2, BackColor = Theme.Main };

            Panel footer = new Panel { Dock = DockStyle.Bottom, Height = FooterHeight, BackColor = Theme.Surface };
            Panel footerRule = new Panel { Dock = DockStyle.Top, Height = 2, BackColor = Theme.Main };
            footer.Controls.Add(footerRule);

            SecondaryAction = new BrutalButton
            {
                Text = "CANCEL",
                FillColor = Theme.Surface,
                TextColor = Theme.Main,
                Font = Theme.Mono(9.5f, FontStyle.Bold),
                Size = new Size(140, 50),
                Location = new Point(FieldsPadding, 22),
                DialogResult = DialogResult.Cancel
            };
            PrimaryAction = new BrutalButton
            {
                Text = primaryText,
                Font = Theme.Mono(9.5f, FontStyle.Bold),
                Height = 50,
                Top = 22
            };
            PrimaryAction.Width = Math.Max(150, TextRenderer.MeasureText(primaryText, PrimaryAction.Font).Width + 56);
            PrimaryAction.Click += PrimaryAction_Click;
            footer.Resize += (sender, e) => PrimaryAction.Left = footer.ClientSize.Width - FieldsPadding - PrimaryAction.Width;
            footer.Controls.Add(SecondaryAction);
            footer.Controls.Add(PrimaryAction);

            Body = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface };

            Controls.Add(Body);
            Controls.Add(footer);
            Controls.Add(headerRule);
            Controls.Add(header);

            CancelButton = SecondaryAction;
            ResumeLayout(true);
        }

        protected Panel Body { get; }

        protected BrutalButton PrimaryAction { get; }

        protected BrutalButton SecondaryAction { get; }

        protected string Title
        {
            get { return titleLabel.Text; }
            set { titleLabel.Text = value ?? string.Empty; }
        }

        protected int BodyHeight
        {
            set { ClientSize = new Size(ClientSize.Width, HeaderHeight + value + FooterHeight); }
        }

        /// <summary>
        /// Adds a labelled field to the dialog's grid and returns its slot for showing errors.
        /// </summary>
        protected FieldSlot AddField(string caption, Control input, int column, int row, int columnSpan = 1)
        {
            if (fields == null)
            {
                fields = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Theme.Surface,
                    Padding = new Padding(FieldsPadding, 18, FieldsPadding - 18, 6),
                    ColumnCount = 2
                };
                fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
                fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
                Body.Controls.Add(fields);
            }

            while (fieldRows <= row)
            {
                fields.RowStyles.Add(new RowStyle(SizeType.Absolute, FieldSlot.SlotHeight));
                fieldRows++;
                fields.RowCount = fieldRows;
            }

            BrutalTextBox textBox = input as BrutalTextBox;
            if (textBox != null)
            {
                textBox.SurroundColor = Theme.Surface;
            }

            FieldSlot slot = new FieldSlot(caption, input) { Dock = DockStyle.Fill };
            if (firstInput == null)
            {
                firstInput = input;
            }
            fields.Controls.Add(slot, column, row);
            if (columnSpan > 1)
            {
                fields.SetColumnSpan(slot, columnSpan);
            }
            BodyHeight = 18 + fieldRows * FieldSlot.SlotHeight + 6;
            return slot;
        }

        /// <summary>
        /// Makes Enter press the main button and puts the cursor in the first field.
        /// </summary>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            AcceptButton = PrimaryAction.Visible ? PrimaryAction : SecondaryAction;
            BrutalTextBox textBox = firstInput as BrutalTextBox;
            BrutalComboBox comboBox = firstInput as BrutalComboBox;
            if (textBox != null && textBox.Enabled)
            {
                textBox.Focus();
            }
            else if (comboBox != null && comboBox.Enabled)
            {
                comboBox.Focus();
            }
        }

        /// <summary>
        /// Called when the primary button is pressed. Returns true to close the dialog. Subclasses override this to save.
        /// </summary>
        protected virtual bool Save()
        {
            return true;
        }

        /// <summary>
        /// Shows a database error in the dialog. Returns false so the dialog stays open.
        /// </summary>
        protected bool ShowDataError(DataAccessException error, string context)
        {
            ErrorLogger.Log(error, context);
            MessageBox.Show(this, error.Message, "SCAIS - " + context, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        /// <summary>
        /// Creates a styled text box with a placeholder and maximum length.
        /// </summary>
        protected static BrutalTextBox TextField(string placeholder, int maxLength)
        {
            return new BrutalTextBox
            {
                Placeholder = placeholder ?? string.Empty,
                MaxLength = maxLength
            };
        }

        /// <summary>
        /// Runs Save and closes the dialog if it succeeds.
        /// </summary>
        private void PrimaryAction_Click(object sender, EventArgs e)
        {
            bool saved;
            Cursor previous = Cursor;
            Cursor = Cursors.WaitCursor;
            try
            {
                saved = Save();
            }
            finally
            {
                Cursor = previous;
            }

            if (saved)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
