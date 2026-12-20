namespace App.Helpers
{
    /// <summary>
    /// An item in a drop-down list: the text shown and the value behind it.
    /// </summary>
    public class ListOption
    {
        /// <summary>
        /// Creates a list option.
        /// </summary>
        public ListOption(string text, object value)
        {
            Text = text ?? string.Empty;
            Value = value;
        }

        public string Text { get; }

        public object Value { get; }

        /// <summary>
        /// Returns the text shown in the list.
        /// </summary>
        public override string ToString()
        {
            return Text;
        }
    }
}
