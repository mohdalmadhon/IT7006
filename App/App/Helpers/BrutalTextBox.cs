using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace App.Helpers
{
    /// <summary>
    /// Visual state of an input: normal, error or valid.
    /// </summary>
    public enum FieldState
    {
        Normal,
        Error,
        Valid
    }

    /// <summary>
    /// A text box with the SCAIS look, a placeholder and an error or valid state.
    /// </summary>
    public class BrutalTextBox : UserControl
    {
        private const int CueBannerMessage = 0x1501;

        private readonly TextBox input = new TextBox();
        private readonly Label hintLabel = new Label();
        private FieldState state = FieldState.Normal;
        private Color surroundColor = Theme.Surface;
        private string placeholder = string.Empty;
        private int shadowOffset = 4;
        private bool focused;

        /// <summary>
        /// Windows API call used to show the placeholder text inside the inner text box.
        /// </summary>
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, string lParam);

        /// <summary>
        /// Creates the text box.
        /// </summary>
        public BrutalTextBox()
        {
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);

            input.BorderStyle = BorderStyle.None;
            input.BackColor = Theme.Surface;
            input.ForeColor = Theme.Main;
            input.Font = Theme.Mono(10.5f, FontStyle.Bold);
            input.TextChanged += (sender, e) => { UpdateHint(); OnTextChanged(e); };
            input.KeyDown += (sender, e) => OnKeyDown(e);
            input.GotFocus += (sender, e) => { focused = true; UpdateHint(); Invalidate(); };
            input.LostFocus += (sender, e) => { focused = false; UpdateHint(); Invalidate(); };
            input.HandleCreated += (sender, e) => ApplyPlaceholder();
            Controls.Add(input);

            hintLabel.AutoSize = false;
            hintLabel.BackColor = Theme.Surface;
            hintLabel.ForeColor = Theme.Sub;
            hintLabel.Font = Theme.Mono(9.5f);
            hintLabel.Visible = false;
            hintLabel.Cursor = Cursors.IBeam;
            hintLabel.Click += (sender, e) => input.Focus();
            Controls.Add(hintLabel);
            hintLabel.BringToFront();

            BackColor = Theme.Surface;
            Size = new Size(300, 50);
            Cursor = Cursors.IBeam;
        }

        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text
        {
            get { return input.Text; }
            set { input.Text = value; }
        }

        public string Placeholder
        {
            get { return placeholder; }
            set
            {
                placeholder = value ?? string.Empty;
                hintLabel.Text = placeholder;
                ApplyPlaceholder();
                UpdateHint();
            }
        }

        public bool UsePasswordChar
        {
            get { return input.UseSystemPasswordChar; }
            set { input.UseSystemPasswordChar = value; }
        }

        public bool Multiline
        {
            get { return input.Multiline; }
            set
            {
                input.Multiline = value;
                input.AcceptsReturn = value;
                input.WordWrap = value;
                input.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None;
                UpdateHint();
                PerformLayout();
            }
        }

        public bool IsSearchBox { get; set; }

        public int MaxLength
        {
            get { return input.MaxLength; }
            set { input.MaxLength = value; }
        }

        public FieldState State
        {
            get { return state; }
            set { state = value; Invalidate(); }
        }

        public Color SurroundColor
        {
            get { return surroundColor; }
            set { surroundColor = value; Invalidate(); }
        }

        public int ShadowOffset
        {
            get { return shadowOffset; }
            set { shadowOffset = value; PerformLayout(); Invalidate(); }
        }

        /// <summary>
        /// Moves the cursor into the text box.
        /// </summary>
        public new bool Focus()
        {
            return input.Focus();
        }

        /// <summary>
        /// Selects all the text.
        /// </summary>
        public void SelectAll()
        {
            input.SelectAll();
        }

        /// <summary>
        /// Moves the cursor into the text box when the border is clicked.
        /// </summary>
        protected override void OnClick(EventArgs e)
        {
            input.Focus();
            base.OnClick(e);
        }

        /// <summary>
        /// Greys out the text box when disabled.
        /// </summary>
        protected override void OnEnabledChanged(EventArgs e)
        {
            input.Enabled = Enabled;
            input.BackColor = Enabled ? Theme.Surface : Theme.Blend(Theme.Surface, Theme.Background, 0.6f);
            Invalidate();
            base.OnEnabledChanged(e);
        }

        /// <summary>
        /// Positions the inner text box and the multi-line placeholder.
        /// </summary>
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            Rectangle face = Theme.FaceRect(ClientSize, shadowOffset);
            int padding = 14;
            input.Width = Math.Max(10, face.Width - padding * 2);
            if (input.Multiline)
            {
                input.Height = Math.Max(20, face.Height - 20);
                input.Location = new Point(face.X + padding, face.Y + 10);
                hintLabel.Bounds = new Rectangle(input.Left + 2, input.Top + 1, Math.Max(10, input.Width - 4), 22);
            }
            else
            {
                input.Location = new Point(face.X + padding, face.Y + (face.Height - input.Height) / 2);
            }
        }

        /// <summary>
        /// Draws the border and shadow in the colour of the current state.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(surroundColor);
            Color border = Theme.Main;
            if (state == FieldState.Error)
            {
                border = Theme.Error;
            }
            else if (state == FieldState.Valid)
            {
                border = Theme.Success;
            }
            else if (focused)
            {
                border = Theme.Accent;
            }
            if (!Enabled)
            {
                border = Theme.Disabled(border);
            }
            Theme.DrawBox(e.Graphics, Theme.FaceRect(ClientSize, shadowOffset), shadowOffset,
                input.BackColor, border, border);
        }

        /// <summary>
        /// Shows the placeholder on multi-line boxes when they are empty and not focused.
        /// </summary>
        private void UpdateHint()
        {
            hintLabel.Visible = input.Multiline && !focused && input.TextLength == 0 && placeholder.Length > 0;
        }

        /// <summary>
        /// Applies the placeholder text to the inner text box.
        /// </summary>
        private void ApplyPlaceholder()
        {
            if (input.IsHandleCreated)
            {
                SendMessage(input.Handle, CueBannerMessage, (IntPtr)1, placeholder);
            }
        }
    }
}
