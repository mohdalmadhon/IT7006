using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace App.Helpers
{
    /// <summary>
    /// A drop-down list with the SCAIS look.
    /// </summary>
    public class BrutalComboBox : UserControl
    {
        private readonly ComboBox list = new ComboBox();
        private readonly Panel clip = new Panel();
        private FieldState state = FieldState.Normal;
        private Color surroundColor = Theme.Surface;
        private int shadowOffset = 4;
        private bool focused;

        /// <summary>
        /// Raised when a different option is selected.
        /// </summary>
        public event EventHandler SelectedIndexChanged;

        /// <summary>
        /// Creates the drop-down.
        /// </summary>
        public BrutalComboBox()
        {
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);

            list.DropDownStyle = ComboBoxStyle.DropDownList;
            list.FlatStyle = FlatStyle.Flat;
            list.BackColor = Theme.Surface;
            list.ForeColor = Theme.Main;
            list.Font = Theme.Mono(10f, FontStyle.Bold);
            list.MaxDropDownItems = 12;
            list.SelectedIndexChanged += (sender, e) =>
            {
                if (state == FieldState.Error)
                {
                    State = FieldState.Normal;
                }
                SelectedIndexChanged?.Invoke(this, e);
            };
            list.GotFocus += (sender, e) => { focused = true; Invalidate(); };
            list.LostFocus += (sender, e) => { focused = false; Invalidate(); };

            clip.BackColor = Theme.Surface;
            clip.Controls.Add(list);
            Controls.Add(clip);

            BackColor = Theme.Surface;
            Size = new Size(260, 50);
        }

        public ComboBox.ObjectCollection Items
        {
            get { return list.Items; }
        }

        public int SelectedIndex
        {
            get { return list.SelectedIndex; }
            set { list.SelectedIndex = value; }
        }

        public object SelectedItem
        {
            get { return list.SelectedItem; }
            set { list.SelectedItem = value; }
        }

        public object SelectedValue
        {
            get
            {
                ListOption option = list.SelectedItem as ListOption;
                return option == null ? list.SelectedItem : option.Value;
            }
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
        /// Replaces the options in the list.
        /// </summary>
        public void SetOptions(IEnumerable<ListOption> options)
        {
            list.BeginUpdate();
            list.Items.Clear();
            foreach (ListOption option in options)
            {
                list.Items.Add(option);
            }
            list.EndUpdate();
            if (list.Items.Count > 0)
            {
                list.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Selects the option with the given value. Returns false if there is none.
        /// </summary>
        public bool SelectValue(object value)
        {
            for (int i = 0; i < list.Items.Count; i++)
            {
                ListOption option = list.Items[i] as ListOption;
                object itemValue = option == null ? list.Items[i] : option.Value;
                if (Equals(itemValue, value))
                {
                    list.SelectedIndex = i;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Moves the cursor to the drop-down.
        /// </summary>
        public new bool Focus()
        {
            return list.Focus();
        }

        /// <summary>
        /// Greys out the drop-down when disabled.
        /// </summary>
        protected override void OnEnabledChanged(EventArgs e)
        {
            list.Enabled = Enabled;
            Color fill = Enabled ? Theme.Surface : Theme.Blend(Theme.Surface, Theme.Background, 0.6f);
            list.BackColor = fill;
            clip.BackColor = fill;
            Invalidate();
            base.OnEnabledChanged(e);
        }

        /// <summary>
        /// Positions the inner list inside the border.
        /// </summary>
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            Rectangle face = Theme.FaceRect(ClientSize, shadowOffset);
            int padding = 10;
            int height = Math.Max(10, list.Height - 2);
            clip.Bounds = new Rectangle(face.X + padding, face.Y + (face.Height - height) / 2,
                Math.Max(10, face.Width - padding * 2), height);
            list.Location = new Point(-1, -1);
            list.Width = clip.Width + 2;
        }

        /// <summary>
        /// Draws the border, shadow and arrow.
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
                clip.BackColor, border, border);
        }
    }
}
