using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace App.Helpers
{
    public enum FieldState
    {
        Normal,
        Error,
        Valid
    }

    public class BrutalTextBox : UserControl
    {
        private const int CueBannerMessage = 0x1501;

        private readonly TextBox input = new TextBox();
        private FieldState state = FieldState.Normal;
        private Color surroundColor = Theme.Surface;
        private string placeholder = string.Empty;
        private int shadowOffset = 4;
        private bool focused;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, string lParam);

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
            input.TextChanged += (sender, e) => OnTextChanged(e);
            input.KeyDown += (sender, e) => OnKeyDown(e);
            input.GotFocus += (sender, e) => { focused = true; Invalidate(); };
            input.LostFocus += (sender, e) => { focused = false; Invalidate(); };
            input.HandleCreated += (sender, e) => ApplyPlaceholder();
            Controls.Add(input);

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
                ApplyPlaceholder();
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
                PerformLayout();
            }
        }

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

        public new bool Focus()
        {
            return input.Focus();
        }

        public void SelectAll()
        {
            input.SelectAll();
        }

        protected override void OnClick(EventArgs e)
        {
            input.Focus();
            base.OnClick(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            input.Enabled = Enabled;
            input.BackColor = Enabled ? Theme.Surface : Theme.Blend(Theme.Surface, Theme.Background, 0.6f);
            Invalidate();
            base.OnEnabledChanged(e);
        }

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
            }
            else
            {
                input.Location = new Point(face.X + padding, face.Y + (face.Height - input.Height) / 2);
            }
        }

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
                border = Theme.Blend(border, Color.White, 0.5f);
            }
            Theme.DrawBox(e.Graphics, Theme.FaceRect(ClientSize, shadowOffset), shadowOffset,
                input.BackColor, border, border);
        }

        private void ApplyPlaceholder()
        {
            if (input.IsHandleCreated)
            {
                SendMessage(input.Handle, CueBannerMessage, (IntPtr)1, placeholder);
            }
        }
    }
}
