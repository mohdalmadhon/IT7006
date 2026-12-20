using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace App.Helpers
{
    /// <summary>
    /// A row of buttons where only one can be selected, like tabs.
    /// </summary>
    public class ToggleGroup : FlowLayoutPanel
    {
        private readonly List<BrutalButton> buttons = new List<BrutalButton>();
        private int selectedIndex = -1;

        /// <summary>
        /// Raised when a different button is selected.
        /// </summary>
        public event EventHandler SelectionChanged;

        /// <summary>
        /// Creates a button for each label and selects the first one.
        /// </summary>
        public ToggleGroup(IEnumerable<string> labels)
        {
            WrapContents = false;
            FlowDirection = FlowDirection.LeftToRight;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Theme.Background;
            Padding = new Padding(0);
            Height = 46;

            foreach (string label in labels)
            {
                AddButton(label);
            }
            if (buttons.Count > 0)
            {
                Select(0);
            }
        }

        public int SelectedIndex
        {
            get { return selectedIndex; }
        }

        public int Count
        {
            get { return buttons.Count; }
        }

        /// <summary>
        /// Selects the button at the given position.
        /// </summary>
        public void Select(int index)
        {
            if (index < 0 || index >= buttons.Count)
            {
                return;
            }

            bool changed = index != selectedIndex;
            selectedIndex = index;
            for (int i = 0; i < buttons.Count; i++)
            {
                bool active = i == index;
                buttons[i].FillColor = active ? Theme.Main : Theme.Surface;
                buttons[i].TextColor = active ? Theme.Surface : Theme.Main;
            }
            if (changed)
            {
                SelectionChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Adds one button to the group.
        /// </summary>
        private void AddButton(string label)
        {
            int index = buttons.Count;
            BrutalButton button = new BrutalButton
            {
                Text = label.ToUpperInvariant(),
                Font = Theme.Mono(8.5f, FontStyle.Bold),
                ShadowOffset = 3,
                Height = 44,
                BackColor = Theme.Background,
                Margin = new Padding(0, 0, 12, 0)
            };
            button.Width = TextRenderer.MeasureText(button.Text, button.Font).Width + 40;
            button.Click += (sender, e) => Select(index);
            buttons.Add(button);
            Controls.Add(button);
        }
    }
}
